using BootstrapBlazor.Components;
using Microsoft.AspNetCore.Components;
using PaasEnergy.SysComponents.MainSys;
using PaasEnergy.SysEntity.MainSys;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace PaasEnergy.SysPages.MainSys
{
    public partial class SysRoleDataMg
    {
        protected List<b_role_data> role_dataList = new List<b_role_data>();

        protected EnergyTable<b_role_data>? TableObj { get; set; }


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
                role_dataList = EormClient_Main.QueryableList<b_role_data>().ToList();

            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }

        protected Task<QueryData<b_role_data>> OnQueryAsync(QueryPageOptions options)
        {
            var menus = role_dataList.Where(t => t.PID == 0).ToList();
            // 处理模糊查询
            if (options.Searches.Any())
            {
                menus = menus.Where(options.Searches.GetFilterFunc<b_role_data>(FilterLogic.Or)).ToList();
            }
            //  处理 Filter 高级搜索
            if (options.CustomerSearches.Any() || options.Filters.Any())
            {
                menus = menus.Where(options.CustomerSearches.Concat(options.Filters).GetFilterFunc<b_role_data>()).ToList();
            }
            foreach (var item in menus)
            {
                item.HasChildren = role_dataList.Any(i => i.PID == item.ID);
            }
            var data = new QueryData<b_role_data>()
            {
                IsFiltered = true,
                IsSearch = true,
                IsSorted = true,
                Items = role_dataList
            };
            return Task.FromResult(data);
        }

        protected Task<IEnumerable<TableTreeNode<b_role_data>>> OnTreeExpand(b_role_data menu)
        {
            return Task.FromResult(role_dataList.Where(m => m.PID == menu.ID).AsEnumerable().Select(i => new TableTreeNode<b_role_data>(i)));
        }

        protected Task<IEnumerable<TableTreeNode<b_role_data>>> TreeNodeConverter(IEnumerable<b_role_data> items)
        {
            // 构造树状数据结构
            var ret = BuildTreeNodes(role_dataList, 0);
            return Task.FromResult(ret);

            IEnumerable<TableTreeNode<b_role_data>> BuildTreeNodes(IEnumerable<b_role_data> items, long parentId)
            {
                var ret = new List<TableTreeNode<b_role_data>>();
                ret.AddRange(items.Where(i => i.PID == parentId).Select((nav, index) => new TableTreeNode<b_role_data>(nav)
                {
                    HasChildren = role_dataList.Any(i => i.PID == nav.ID),
                    IsExpand = false,//menuInfoList.Any(i => i.PID == nav.ID),
                    Items = BuildTreeNodes(role_dataList.Where(i => i.PID == nav.ID), nav.ID)
                }));
                return ret;
            }
        }

        protected bool ModelEqualityComparer(b_role_data x, b_role_data y) => x.ID == y.ID;
        #endregion 查询并实现树形

        #region 数据角色操作
        protected void OnAdd()
        {
            if (_StateProvider is null)
            {
                return;
            }
            OnToggleIconDialog_Editor(new b_role_data(), "添加数据角色");
        }

        protected void OnEdit(b_role_data items)
        {
            if (_StateProvider is null)
            {
                return;
            }
            OnToggleIconDialog_Editor(items, "编辑数据角色");
        }

        protected void OnToggleIconDialog_Editor(b_role_data items, string title)
        {
            MyFun.OnToggleDialog_Editor<RoleDataEditor>(_DialogService, _StateProvider, title,
           new Dictionary<string, object?>()
           {
               [nameof(RoleDataEditor.Value)] = items,
               [nameof(RoleDataEditor.role_dataList)] = role_dataList,
               [nameof(RoleDataEditor.EditSaveOk)] = EventCallback.Factory.Create<SaveDatEvent>(this, EditSaveOk)
           });
        }

        protected async Task EditSaveOk(SaveDatEvent sde)
        {
            if (sde.SaveType == SaveDatType.Insert)
            {
                role_dataList.Add((b_role_data)sde.Data);
            }
            else
            {
                b_role_data roledata = role_dataList.FirstOrDefault(t => t.ID == ((b_role_data)sde.Data).ID);
                EormFun.PropertCopy((b_role_data)sde.Data, roledata);
            }

            await TableObj.QueryAsync();
        }

        protected async Task<Task> OnDel(b_role_data items)
        {
            long tsno = EormClient_Main.Transaction_Make();
            try
            {
                EormClient_Main.ExecuteSql($"Delete From `b_user_role_data` Where `ID_RoleData`={items.ID}");
                EormClient_Main.ExecuteSql($"Delete From `b_role_data` Where `ID`={items.ID}");
                EormClient_Main.Transaction_CommitClose(tsno);
                TableObj.QueryAsync();
                SelectItemTitle = "";
                T_Data_Items.Clear();
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                EormClient_Main.Transaction_RollbackClose(tsno);
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
            return Task.CompletedTask;
        }
        #endregion 数据角色操作

        #region 用户绑定操作
        protected List<T_Datas> T_Data_Items = new List<T_Datas>();

        protected string SelectItemTitle = "";
        protected b_role_data SelectItems = null;

        protected void SelectRole(b_role_data items)
        {
            SelectItemTitle = items.DName;
            SelectItems=items;

            try
            {
                var strSql = $@"
SELECT
	`b_user`.`ID`,
	`b_user`.`UserNo`,
	`b_user`.`Uname`,
	`b_user`.`LoginName`,
	`b_user`.`IsDel`,
	`b_user`.`EntName`,
	`b_user_role_data`.`ID_RoleData`,
	`b_user_sys`.`ID_Sys`,
	`b_user_ent`.`ID_Ent`
FROM
	`b_user`
	LEFT JOIN b_user_ent ON `b_user`.`ID` = `b_user_ent`.`ID_User`
	LEFT JOIN b_user_role_data ON `b_user`.`ID` = `b_user_role_data`.`ID_User`
	LEFT JOIN b_user_sys ON `b_user`.`ID` = `b_user_sys`.`ID_User`
WHERE
	`b_user`.`IsDel`=0
	AND `b_user_ent`.`ID_Ent` = {_ID_Ent}
	AND `b_user_sys`.`ID_Sys` = {_ID_Sys}
	AND `b_user_role_data`.`ID_RoleData` = {items.ID}
";
                T_Data_Items = EormClient_Main.ExecuteReader<T_Datas>(strSql).ToList();
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }
        /// <summary>
        /// 绑定用户
        /// </summary>
        protected void ItemAddUserToRdt()
        {
            if (null == SelectItems)
            {
                _MsgBox.Show("请先选择角色", AlertTypes.Warning);
                return;
            }
            MyFun.OnToggleDialog_Editor<RoleDataUserEditor>(_DialogService, _StateProvider, "绑定用户",
       new Dictionary<string, object?>()
       {
           [nameof(RoleDataUserEditor.RoleData)] = SelectItems,
           [nameof(RoleDataUserEditor.EditSaveOk)] = EventCallback.Factory.Create<SaveDatEvent>(this, RoleDataUserEditor_SaveOk)
       });
        }


        protected async Task RoleDataUserEditor_SaveOk(SaveDatEvent sde)
        {
            long tsno = 0;
            try
            {

                List<UserEntity> SelectedUserItems=(List<UserEntity>)sde.Data;
                List<Entity_b_user_role_data> urdList = new List<Entity_b_user_role_data>();
                foreach (var item in SelectedUserItems)
                {
                    Entity_b_user_role_data urd=new Entity_b_user_role_data();
                    urd.ID_RoleData = SelectItems.ID;
                    urd.ID_User = item.ID;
                    urdList.Add(urd);
                }

                tsno = EormClient_Main.Transaction_Make();
                EormClient_Main.InsertableOrUp_IsData(urdList,tsno);
                EormClient_Main.Transaction_CommitClose(tsno);
                SelectRole(SelectItems);
            }
            catch (Exception ex)
            {
                EormClient_Main.Transaction_RollbackClose(tsno);
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }

        protected async Task<Task> OnDelUser(T_Datas items)
        {
            try
            {
                EormClient_Main.ExecuteSql($"Delete From `b_user_role_data` Where `ID_User`={items.ID} and `ID_RoleData`={items.ID_RoleData}");
                T_Data_Items.Remove(items);
                await InvokeAsync(StateHasChanged);
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
            return Task.CompletedTask;
        }
        #endregion 用户绑定操作

        #region 实例

        /// <summary>
        /// 用户关联数据角色表
        /// </summary>
        [Table("b_user_role_data")]
        public class Entity_b_user_role_data
        {

            /// <summary> 
            /// 用户ID 
            /// </summary> 
            [Column("b_user_role_data.ID_User"), Display(Name = "用户ID"), Required(ErrorMessage = "请输入用户ID")]
            public long ID_User { get; set; }

            /// <summary> 
            /// 数据角色ID 
            /// </summary> 
            [Column("b_user_role_data.ID_RoleData"), Display(Name = "数据角色ID"), Required(ErrorMessage = "请输入数据角色ID")]
            public long ID_RoleData { get; set; }
        }

        /// <summary>
        /// 数据权限角色表  职称表 ID10以下为系统内部角色
        /// </summary>
        [Table("b_role_data")]
        public class b_role_data
        {

            /// <summary> 
            ///  
            /// </summary> 
            [Column("b_role_data.ID"), TreeDataID]
            public long ID { get; set; }

            /// <summary> 
            /// 名称 
            /// </summary> 
            [Column("b_role_data.DName"), Display(Name = "名称"), Required(ErrorMessage = "请输入名称"), TreeDataMainText]
            public string DName { get; set; }

            /// <summary> 
            /// 说明 
            /// </summary> 
            [Column("b_role_data.LabelTitle"), Display(Name = "说明")]
            public string LabelTitle { get; set; }

            /// <summary> 
            ///  
            /// </summary> 
            [Column("b_role_data.PID"), TreeDataPID]
            public long PID { get; set; }

            /// <summary> 
            /// 级数 
            /// </summary> 
            [Column("b_role_data.level"), Display(Name = "级数"), Required(ErrorMessage = "请输入级数")]
            public int level { get; set; }

            /// <summary> 
            /// 节点路径 
            /// </summary> 
            [Column("b_role_data.ChildPath"), Display(Name = "节点路径")]
            public string ChildPath { get; set; }

            /// <summary> 
            ///  
            /// </summary> 
            [Column("b_role_data.OtherID")]
            public string OtherID { get; set; }

            /// <summary>
            /// 
            /// </summary>
            public bool HasChildren { get; set; }
        }

        /// <summary>
        /// 用户表
        /// </summary>
        [Table("b_user,b_user_ent,b_user_sys,b_user_role_data")]
        protected class T_Datas
        {
            /// <summary> 
            ///  
            /// </summary> 
            [Column("b_user.ID")]
            public long ID { get; set; }

            /// <summary> 
            /// 用户编号 
            /// </summary> 
            [Column("b_user.UserNo"), DisplayName("用户编号")]
            public string UserNo { get; set; }

            /// <summary> 
            /// 企业ID 
            /// </summary> 
            [Column("b_user_ent.ID_Ent")]
            public long ID_Ent { get; set; }

            /// <summary> 
            /// 数据角色ID 
            /// </summary> 
            [Column("b_user_role_data.ID_RoleData")]
            public long ID_RoleData { get; set; }

            /// <summary> 
            /// 系统ID 
            /// </summary> 
            [Column("b_user_sys.ID_Sys")]
            public long ID_Sys { get; set; }

            /// <summary> 
            /// 姓名 
            /// </summary> 
            [Column("b_user.Uname"), DisplayName("姓名")]
            public string Uname { get; set; }

            /// <summary> 
            /// 登录名 
            /// </summary> 
            [Column("b_user.LoginName")]
            public string LoginName { get; set; }

            /// <summary> 
            /// 删除标记 
            /// </summary> 
            [Column("b_user.IsDel")]
            public bool IsDel { get; set; }

            /// <summary> 
            /// 企业名 
            /// </summary> 
            [Column("b_user.EntName")]
            public string EntName { get; set; }
        }

        /// <summary>
        /// 用户表
        /// </summary>
        [Table("b_user,b_user_ent,b_user_sys")]
        public class UserEntity
        {
            /// <summary> 
            ///  
            /// </summary> 
            [Column("b_user.ID")]
            public long ID { get; set; }

            /// <summary> 
            /// 用户编号 
            /// </summary> 
            [Column("b_user.UserNo"),DisplayName("用户编号")]
            public string UserNo { get; set; }

            /// <summary> 
            /// 企业ID 
            /// </summary> 
            [Column("b_user_ent.ID_Ent")]
            public long ID_Ent { get; set; }

            /// <summary> 
            /// 系统ID 
            /// </summary> 
            [Column("b_user_sys.ID_Sys")]
            public long ID_Sys { get; set; }

            /// <summary> 
            /// 姓名 
            /// </summary> 
            [Column("b_user.Uname"), DisplayName("姓名")]
            public string Uname { get; set; }

            /// <summary> 
            /// 登录名 
            /// </summary> 
            [Column("b_user.LoginName")]
            public string LoginName { get; set; }

            /// <summary> 
            /// 删除标记 
            /// </summary> 
            [Column("b_user.IsDel")]
            public bool IsDel { get; set; }

            /// <summary> 
            /// 企业名 
            /// </summary> 
            [Column("b_user.EntName")]
            public string EntName { get; set; }

        }

        #endregion 实例
    }
}
