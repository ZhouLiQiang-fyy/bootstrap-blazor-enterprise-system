using BootstrapBlazor.Components;
using Microsoft.AspNetCore.Components;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cms;
using PaasEnergy.SysComponents.MainSys;
using PaasEnergy.SysEntity;
using PaasEnergy.SysEntity.MainSys;
using System.Diagnostics.CodeAnalysis;

namespace PaasEnergy.SysPages.MainSys
{
    public class SysRoleMgBase : BaseLayoutComponent
    {
        protected List<b_role> Data_role = new List<b_role>();

        /// <summary> 
        /// 组件初始化 
        /// </summary> 
        /// <returns></returns> 
        protected override void OnInitialized()
        {
            try
            {
                Data_role = EormClient_Main.QueryableList<b_role>(new EormSqlParameter("ID_Sys", _ID_Sys),
                    new EormSqlParameter("ID_Ent", _ID_Ent)
                    ).ToList();

            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }

        }

        #region 角色管理
        protected void OnAddRole()
        {
            OnToggleIconDialog_Editor(new b_role(), "添加角色");
        }

        protected void OnEditRole(b_role item)
        {
            OnToggleIconDialog_Editor(item, "添加角色");
        }

        /// <summary>
        /// 添加编辑窗口
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        protected async void OnToggleIconDialog_Editor(b_role item, string Title)
        {
            MyFun.OnToggleDialog_Editor<RoleEditor>(_DialogService, _StateProvider, Title, 
                new Dictionary<string, object?>()
            {
                [nameof(RoleEditor.Value)] = item,
                [nameof(RoleEditor.EditSaveOk)] = EventCallback.Factory.Create<SaveDatEvent>(this, EditSaveOk)
            });
        }

        protected async Task EditSaveOk(SaveDatEvent sde)
        {
            if (sde.SaveType == SaveDatType.Insert)
            {
                Data_role.Add((b_role)sde.Data);
            }           
        }

        protected async Task<Task> OnDelRole(b_role item)
        {
            try
            {
                List<string> sqlstrList = new List<string>();
                sqlstrList.Add("Delete from b_role_menu where ID_Role=" + item.ID.ToString());
                sqlstrList.Add("Delete from b_role where ID=" + item.ID.ToString());
                EormClient_Main.ExecuteSql(sqlstrList);
                Data_role.Remove(item);

                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
            return Task.CompletedTask;
        }

        protected void OnRoleSelect(b_role item)
        {
            SelectDataMenu(item);
        }

        protected Task OnClose()
        {
            return Task.CompletedTask;
        }

        protected Task OnStateChanged(b_role item)
        {
            if (item.IsSuper)
            {
                item.IsOk = true;
                _MsgBox.Show("平台超级角色不能修改有效值");
                return Task.CompletedTask;
            }

            try
            {
                EormClient_Main.ExecuteSql("Update `b_role` Set `IsOk`=@IsOk Where ID = " + item.ID,new EormSqlParameter("IsOk", item.IsOk));
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
            return Task.CompletedTask;
        }

        #endregion 角色管理

        #region "菜单权限管理"
        protected string SelectItemTitle = "";

        protected b_role SelectItem = new b_role();

        protected List<Role_Menu_Jur> menuInfoList = new List<Role_Menu_Jur>();

        protected async void SelectDataMenu(b_role item)
        {
            string sqlstr = "";
            SelectItemTitle = $"选择了[{item.Rname}]下的权限：  {item.Explanatory}";
            try
            {
                SelectItem = item;

                sqlstr = "Select A.`ID`,A.`PID`,A.`Levels`,A.`SNO`,A.`Names`,A.`IconName`,A.`Url`,A.`ChildPath`,A.`JurDef`,B.JurValue,B.IsShow,B.ID_Role \r\n" +
                "From `b_menu` A,b_role_menu B \r\n" +
                "Where A.ID=B.ID_Menu AND A.`ID_Sys` = " + _ID_Sys.ToString() + " AND B.ID_Role=" + item.ID.ToString();

                menuInfoList = EormClient_Main.ExecuteReader<Role_Menu_Jur>(sqlstr).OrderBy(t => t.PID).ThenBy(t => t.SNO).ToList();

                foreach (Role_Menu_Jur rmj in menuInfoList)
                {
                    List<Me_jure_num> jurValue = EormFun.FromJSON<List<Me_jure_num>>(rmj.JurValue);
                    rmj.BulidList = EormFun.FromJSON<List<Me_jure_num_show>>(rmj.JurDef);

                    var vx = rmj.BulidList.Where(i => i.ID == 1).FirstOrDefault();
                    if (null != vx)
                    {
                        rmj.BulidList.Remove(vx);
                    }

                    foreach (var jur in rmj.BulidList)
                    {
                        jur.IsJur = false;
                        foreach (var itemValue in jurValue)
                        {
                            if (jur.ID == itemValue.ID)
                            {
                                jur.IsJur = true;
                                break;
                            }
                        }
                    }
                }
          
                await TableObj.QueryAsync();
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }

        protected EnergyTable<Role_Menu_Jur>? TableObj { get; set; }

        #region 树形数据处理
        protected Task<QueryData<Role_Menu_Jur>> OnQueryAsync(QueryPageOptions options)
        {
            var menus = menuInfoList.Where(t => t.PID == 0).OrderBy(t => t.SNO).ToList();
            // 处理模糊查询
            if (options.Searches.Any())
            {
                menus = menus.Where(options.Searches.GetFilterFunc<Role_Menu_Jur>(FilterLogic.Or)).ToList();
            }
            //  处理 Filter 高级搜索
            if (options.CustomerSearches.Any() || options.Filters.Any())
            {
                menus = menus.Where(options.CustomerSearches.Concat(options.Filters).GetFilterFunc<Role_Menu_Jur>()).ToList();
            }
            foreach (var item in menus)
            {
                item.HasChildren = menuInfoList.Any(i => i.PID == item.ID);
            }
            var data = new QueryData<Role_Menu_Jur>()
            {
                IsFiltered = true,
                IsSearch = true,
                IsSorted = true,
                Items = menuInfoList
            };
            return Task.FromResult(data);
        }

        protected Task<IEnumerable<TableTreeNode<Role_Menu_Jur>>> OnTreeExpand(Role_Menu_Jur menu)
        {
            return Task.FromResult(menuInfoList.Where(m => m.PID == menu.ID).OrderBy(m => m.SNO).AsEnumerable().Select(i => new TableTreeNode<Role_Menu_Jur>(i)));
        }

        protected Task<IEnumerable<TableTreeNode<Role_Menu_Jur>>> TreeNodeConverter(IEnumerable<Role_Menu_Jur> items)
        {
            // 构造树状数据结构
            var ret = BuildTreeNodes(menuInfoList, 0);
            return Task.FromResult(ret);

            IEnumerable<TableTreeNode<Role_Menu_Jur>> BuildTreeNodes(IEnumerable<Role_Menu_Jur> items, long parentId)
            {
                var ret = new List<TableTreeNode<Role_Menu_Jur>>();
                ret.AddRange(items.Where(i => i.PID == parentId).Select((nav, index) => new TableTreeNode<Role_Menu_Jur>(nav)
                {
                    HasChildren = menuInfoList.Any(i => i.PID == nav.ID),
                    IsExpand = false,//menuInfoList.Any(i => i.PID == nav.ID),
                    Items = BuildTreeNodes(menuInfoList.Where(i => i.PID == nav.ID), nav.ID)
                }));
                return ret;
            }
        }

        protected bool ModelEqualityComparer(Role_Menu_Jur x, Role_Menu_Jur y) => x.ID == y.ID;
        #endregion 树形数据处理

        protected Task OnStateChanged_MenuJur(Role_Menu_Jur item)
        {
            try
            {
                EormClient_Main.ExecuteSql($"Update `b_role_menu` Set `IsShow`=@IsShow Where `ID_Role` = {item.ID_Role} and `ID_Menu` = {item.ID}", 
                    new EormSqlParameter("IsShow", item.IsShow));
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
            return Task.CompletedTask;
        }

        protected Task OnStateChanged_SaveJur(Role_Menu_Jur item)
        {
            try
            {
                List<Me_jure_num> jurValue = new List<Me_jure_num>();

                foreach (var mjns in item.BulidList)
                {
                    if (mjns.IsJur)
                    {
                        Me_jure_num mjnx=new Me_jure_num();
                        mjnx.ID = mjns.ID;
                        mjnx.JurName = mjns.JurName;
                        mjnx.JurEname = mjns.JurEname;
                        mjnx.SNO = mjns.SNO;
                        jurValue.Add(mjnx);
                    }
                }
                string JsonJurValue = EormFun.ToJSON(jurValue);

                EormClient_Main.ExecuteSql("Update b_role_menu Set JurValue=@JurValue where ID_Role=" + item.ID_Role.ToString() + 
                    " and ID_Menu=" + item.ID.ToString(),
                    new EormSqlParameter("JurValue", JsonJurValue));
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
            return Task.CompletedTask;
        }
        #endregion  "菜单权限管理"
    }
}
