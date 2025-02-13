using BootstrapBlazor.Components;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using PaasEnergy.SysComponents.MainSys;
using PaasEnergy.SysEntity;
using PaasEnergy.SysEntity.MainSys;
using System.Diagnostics.CodeAnalysis;

namespace PaasEnergy.SysPages.MainSys
{
    public class SysMenuEditBase : BaseLayoutComponent
    {
        protected List<b_menu> menuInfoList = new List<b_menu>();

        protected EnergyTable<b_menu>? TableObj { get; set; }

        [Inject]
        [NotNull]
        protected IStringLocalizer<Eormjure_num>? Localizer { get; set; }

        /// <summary> 
        /// 组件呈现之后事件 
        /// </summary> 
        /// <param name="firstRender"></param> 
        /// <returns></returns> 
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender == false)
            {
                return;
            }
            SelectData();
        }

        #region 查询并实现树形
        protected async void SelectData()
        {
            string sqlstr = "";
            try
            {
                menuInfoList = EormClient_Main.QueryableList<b_menu>(new EntityOrm.DB.EormSqlParameter("ID_Sys", _ID_Sys)).OrderBy(t => t.PID).ThenBy(t => t.SNO).ToList();

            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }

        protected Task<QueryData<b_menu>> OnQueryAsync(QueryPageOptions options)
        {
            var menus = menuInfoList.Where(t => t.PID == 0).OrderBy(t => t.SNO).ToList();
            // 处理模糊查询
            if (options.Searches.Any())
            {
                menus = menus.Where(options.Searches.GetFilterFunc<b_menu>(FilterLogic.Or)).ToList();
            }
            //  处理 Filter 高级搜索
            if (options.CustomerSearches.Any() || options.Filters.Any())
            {
                menus = menus.Where(options.CustomerSearches.Concat(options.Filters).GetFilterFunc<b_menu>()).ToList();
            }
            foreach (var item in menus)
            {
                item.HasChildren = menuInfoList.Any(i => i.PID == item.ID);
            }
            var data = new QueryData<b_menu>()
            {
                IsFiltered = true,
                IsSearch = true,
                IsSorted = true,
                Items = menuInfoList
            };
            return Task.FromResult(data);
        }

        protected Task<IEnumerable<TableTreeNode<b_menu>>> OnTreeExpand(b_menu menu)
        {
            return Task.FromResult(menuInfoList.Where(m => m.PID == menu.ID).OrderBy(m => m.SNO).AsEnumerable().Select(i => new TableTreeNode<b_menu>(i)));
        }

        protected Task<IEnumerable<TableTreeNode<b_menu>>> TreeNodeConverter(IEnumerable<b_menu> items)
        {
            // 构造树状数据结构
            var ret = BuildTreeNodes(menuInfoList, 0);
            return Task.FromResult(ret);

            IEnumerable<TableTreeNode<b_menu>> BuildTreeNodes(IEnumerable<b_menu> items, long parentId)
            {
                var ret = new List<TableTreeNode<b_menu>>();
                ret.AddRange(items.Where(i => i.PID == parentId).Select((nav, index) => new TableTreeNode<b_menu>(nav)
                {
                    HasChildren = menuInfoList.Any(i => i.PID == nav.ID),
                    IsExpand = false,//menuInfoList.Any(i => i.PID == nav.ID),
                    Items = BuildTreeNodes(menuInfoList.Where(i => i.PID == nav.ID), nav.ID)
                }));
                return ret;
            }
        }

        protected bool ModelEqualityComparer(b_menu x, b_menu y) => x.ID == y.ID;
        #endregion 查询并实现树形

        protected void OnAddMenu()
        {
            if (_StateProvider is null)
            {
                return;
            }
            OnToggleIconDialog_MenuEditor(new SysEntity.MainSys.b_menu(), "添加菜单");
        }

        protected void OnEditMenu(b_menu item)
        {
            if (_StateProvider is null) { return; }
            OnToggleIconDialog_MenuEditor(item, "修改菜单");
        }

        protected Task OnClose()
        {
            return Task.CompletedTask;
        }

        protected async Task<Task> OnDelMenu(b_menu item)
        {
            try
            {
                int Ct = menuInfoList.Where(i => i.PID == item.ID).Count();
                if (Ct > 0)
                {
                    _MsgBox.Show("不能删除父级菜单！", AlertTypes.Info);
                    return Task.CompletedTask;
                }

                List<string> sqlstrList = new List<string>();
                sqlstrList.Add("Delete From b_role_menu Where ID_Menu=" + item.ID.ToString());
                sqlstrList.Add("Delete From b_menu Where ID=" + item.ID.ToString());

                EormClient_Main.ExecuteSql(sqlstrList);
                menuInfoList.Remove(item);
                await TableObj.QueryAsync();
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
            return Task.CompletedTask;
        }

        /// <summary>
        /// 菜单添加编辑窗口
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        protected async void OnToggleIconDialog_MenuEditor(b_menu item, string Title)
        {
            MyFun.OnToggleDialog_Editor<MenuEditor>(_DialogService, _StateProvider,Title,
                new Dictionary<string, object?>()
            {
                [nameof(MenuEditor.Value)] = item,
                [nameof(MenuEditor.MenusList)] = menuInfoList,
                [nameof(MenuEditor.EditSaveOk)] = EventCallback.Factory.Create<SaveDatEvent>(this, EditSaveOk)
            });   
        }

        protected async Task EditSaveOk(SaveDatEvent sde)
        {
            if (sde.SaveType == SaveDatType.Insert)
            {
                menuInfoList.Add((b_menu)sde.Data);
            }
            else
            {
                b_menu menu = menuInfoList.FirstOrDefault(t => t.ID == ((b_menu)sde.Data).ID);
                EormFun.PropertCopy((b_menu)sde.Data, menu);
            }
            menuInfoList = menuInfoList.OrderBy(t => t.PID).ThenBy(t => t.SNO).ToList();
            await TableObj.QueryAsync();
        }

        #region 定义权限
        protected void OnEditJure(b_menu item)
        {
            if (_StateProvider is null) { return; }
            OnToggleIconDialog_Jure(item);
        }

        /// <summary>
        /// 权限编辑窗口
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        protected async void OnToggleIconDialog_Jure(b_menu item)
        {
            MyFun.OnToggleDialog_Editor<JureEditor>(_DialogService, _StateProvider, $"定义权限[{item.Names}]",
                new Dictionary<string, object?>()
            {
                [nameof(JureEditor.MenuItem)] = item,
                [nameof(RoleEditor.EditSaveOk)] = EventCallback.Factory.Create<SaveDatEvent>(this, SaveOk)
            });
        }

        protected async Task SaveOk(SaveDatEvent sde)
        {
            StateHasChanged();
        }
        #endregion 定义权限

    }
}
