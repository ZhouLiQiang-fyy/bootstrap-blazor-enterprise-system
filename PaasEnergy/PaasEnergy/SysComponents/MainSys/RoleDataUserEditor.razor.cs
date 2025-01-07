using System.ComponentModel;
using static PaasEnergy.SysPages.MainSys.SysRoleDataMg;

namespace PaasEnergy.SysComponents.MainSys
{
    public partial class RoleDataUserEditor : BaseEditorForm
    {
        [Parameter]
        public b_role_data RoleData { get; set; }


        protected List<UserEntity> UserData { get; set; }

        protected WhereParameterEntity_b_user WPEuser = new WhereParameterEntity_b_user();

        protected List<UserEntity> SelectedItems { get; set; } = new List<UserEntity>();

        protected void OnClickSelect()
        {
            try
            {
                UserData = EormClient_Main.QueryableList<UserEntity, WhereParameterEntity_b_user>(WPEuser,null,
                    new EormSqlParameter("ID_Ent",_ID_Ent),
                    new EormSqlParameter("ID_Sys",_ID_Sys)
                    ).ToList();
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }


        protected List<UserEntity> SelectUserData { get; set; } = new List<UserEntity>();

        protected List<UserEntity> SelectedUserItems { get; set; } = new List<UserEntity>();


        protected void OnClickSelectAdd()
        {
            if (null == SelectedItems || SelectedItems.Count == 0)
            {
                return;
            }

            try
            {
                foreach (var item in SelectedItems)
                {
                    var itemx = SelectUserData.Where(t => t.ID == item.ID);

                    if (null == itemx || itemx.Count() == 0)
                    {
                        SelectUserData.Add(item);
                    }
                }

            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }

        protected void OnClickSelectDel()
        {
            if (null == SelectedUserItems || SelectedUserItems.Count == 0)
            {
                return;
            }
            try
            {
                foreach (var item in SelectedUserItems)
                {
                    SelectUserData.Remove(item);
                }
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }

        protected async void OnSave()
        {
            if (null == SelectUserData || SelectUserData.Count == 0)
            {
                return;
            }
            try
            {
                SaveDatEvent sde=new SaveDatEvent();
                sde.Data = SelectUserData;
                op.CloseDialogAsync();
                await EditSaveOk.InvokeAsync(sde);
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }

        #region 实例
        //条件参数对象 
        protected class WhereParameterEntity_b_user
        {
            /// <summary> 
            /// 用户编号 
            /// </summary> 
            [EormParameter("b_user", "UserNo"), DisplayName("用户编号")]
            public string UserNo { get; set; }

            /// <summary> 
            /// 姓名 
            /// </summary> 
            [EormParameter("b_user", "Uname"), DisplayName("姓名")]
            public string Uname { get; set; }
        }
        #endregion 实例
    }
}
