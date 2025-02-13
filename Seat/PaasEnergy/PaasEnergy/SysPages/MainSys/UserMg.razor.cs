using BootstrapBlazor.Components;
using EntityOrm.DbObj;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MySql.Data.MySqlClient;
using PaasEnergy.SysComponents.MainSys;
using PaasEnergy.SysEntity;
using PaasEnergy.SysEntity.MainSys;
using System.Configuration;
using System.Dynamic;
using System.Security.Cryptography;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PaasEnergy.SysPages.MainSys
{
    public class UserMgBase : BaseLayoutComponent
    {
        protected b_user_Where _b_user_Where = new b_user_Where();

        private List<b_user> Dat;

        /// <summary>
        /// 异步查询事件
        /// </summary>
        /// <param name="options"></param>
        /// <returns></returns>
        protected Task<QueryData<b_user>> OnQueryAsync(QueryPageOptions options)
        {
            EormPageInfo _PageInfo = new EormPageInfo();
            _PageInfo.PageSize = options.PageItems;
            _PageInfo.PageInx = options.PageIndex;

            if (!string.IsNullOrWhiteSpace(_b_user_Where.Uname))
            {
                _b_user_Where.Uname = $"%{_b_user_Where.Uname}%";
            }

            if (!string.IsNullOrWhiteSpace(_b_user_Where.LoginName))
            {
                _b_user_Where.LoginName = $"%{_b_user_Where.LoginName}%";
            }

            if (_b_user_Where.IsDel == false)
            {
                _b_user_Where.IsDel = null;
            }

            List<b_user> items = EormClient_Main.QueryableList<b_user, b_user_Where>(_b_user_Where, _PageInfo).ToList();

            Dat = items;

            

            _b_user_Where = new b_user_Where();
            return Task.FromResult(new QueryData<b_user>() { Items = items, TotalCount = _PageInfo.DataCount, IsSorted = true, IsFiltered = true, IsSearch = true });
        }

        #region 用户管理
        protected void OnAddUser()
        {
            OnToggleDialog_Editor(new b_user(), "添加用户");
        }

        protected void OnEditUser(b_user item)
        {
            OnToggleDialog_Editor(item, "修改用户");
        }

        /// <summary>
        /// 添加编辑窗口
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        protected async void OnToggleDialog_Editor(b_user item, string Title)
        {
            MyFun.OnToggleDialog_Editor<UserEditor>(_DialogService, _StateProvider, Title,
                new Dictionary<string, object?>()
                {
                    [nameof(UserEditor.Value)] = item,
                    [nameof(UserEditor.EditSaveOk)] = EventCallback.Factory.Create<SaveDatEvent>(this, EditSaveOk),
                });
        }

        protected async Task EditSaveOk(SaveDatEvent sde)
        {
            if (sde.SaveType == SaveDatType.Insert)
            {

            }
        }

        protected async Task<Task> OnDelUser(b_user item)
        {
            if (item.ID == 1)
            {
                _MsgBox.Show("平台系统超级账号不能被删除！", AlertTypes.Warning);
                return Task.CompletedTask;
            }

            DialogResult result = await _MsgBox.ShowDialog("是否删除用户[" + item.Uname + "]？注意：此用户已使用则只能打上删除标志！！！");
            if (!(result == DialogResult.Yes))
            {
                return Task.CompletedTask;
            }

            try
            {
                EormClient_Main.ExecuteSql("Update b_user set IsDel=1 Where ID=" + item.ID.ToString());

                if (null != Dat)
                {
                    Dat.Remove(item);
                }

                await InvokeAsync(StateHasChanged);

                List<string> Sqlstr_list = new List<string>();
                Sqlstr_list.Add("Delete from b_user_ent Where ID_User=" + item.ID.ToString());
                Sqlstr_list.Add("Delete from b_user_role Where ID_User=" + item.ID.ToString());
                Sqlstr_list.Add("Delete from b_user_role_data Where ID_User=" + item.ID.ToString());
                Sqlstr_list.Add("Delete from b_user_sys Where ID_User=" + item.ID.ToString());
                Sqlstr_list.Add("Delete from b_user_union Where ID_User=" + item.ID.ToString());

                Sqlstr_list.Add("Delete from b_user Where ID=" + item.ID.ToString());
                EormClient_Main.ExecuteSql(Sqlstr_list);


            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
            return Task.CompletedTask;
        }


        protected async void OnChgPws(b_user item)
        {
            var refv = await _MsgBox.ShowDialog("是否重置[" + item.Uname + "]用户的密码？");
            if (!(refv == DialogResult.Yes))
            {
                return;
            }
            try
            {
                string NewPw = EormFun.NumberGet(6, false);
                EormClient_Main.ExecuteSql("Update b_user set Pws=@Pws Where ID=" + item.ID.ToString(),
                    new EormSqlParameter("Pws", EormFun.MD5EncryptTo32Byte(NewPw)));
                _MsgBox.Show("重置成功！新密码为：" + NewPw);
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }

        protected Task OnClose()
        {
            return Task.CompletedTask;
        }
        #endregion 用户管理

        #region 分配企业
        protected void User_EntSet(b_user itemData)
        {
            if (itemData.ID == 1)
            {
                _MsgBox.Show("平台系统超级账号无需配置企业！", AlertTypes.Warning);
                return;
            }

            MyFun.OnToggleDialog_Editor<UserEntSet>(_DialogService, _StateProvider, "分配企业",
                new Dictionary<string, object?>()
                {
                    [nameof(UserEntSet.Value)] = itemData,
                }
                );
        }
        #endregion 分配企业

        #region 分配系统
        protected void User_SysSet(b_user itemData)
        {
            if (itemData.ID == 1)
            {
                _MsgBox.Show("平台系统超级账号无需配置系统！", AlertTypes.Warning);
                return;
            }

            MyFun.OnToggleDialog_Editor<UserSysSet>(_DialogService, _StateProvider, "分配系统",
                new Dictionary<string, object?>()
                {
                    [nameof(UserSysSet.Value)] = itemData,
                }
                );
        }
        #endregion 分配系统

        #region 分配系统
        protected void User_RoleSet(b_user itemData)
        {
            if (itemData.ID == 1)
            {
                _MsgBox.Show("平台系统超级账号无需配置角色！", AlertTypes.Warning);
                return;
            }

            MyFun.OnToggleDialog_Editor<UserRoleSet>(_DialogService, _StateProvider, "角色分配",
                new Dictionary<string, object?>()
                {
                    [nameof(UserRoleSet.Value)] = itemData,
                }
                );
        }
        #endregion 分配系统

        #region 数据角色分配
        protected void User_RoleDataSet(b_user itemData)
        {
            if (itemData.ID == 1)
            {
                _MsgBox.Show("平台系统超级账号无需配置数据角色！", AlertTypes.Warning);
                return;
            }

            MyFun.OnToggleDialog_Editor<UserRoleSet>(_DialogService, _StateProvider, "数据角色分配",
                new Dictionary<string, object?>()
                {
                    [nameof(UserRoleSet.Value)] = itemData,
                }
                );
        }
        #endregion 数据角色分配
    }
}
