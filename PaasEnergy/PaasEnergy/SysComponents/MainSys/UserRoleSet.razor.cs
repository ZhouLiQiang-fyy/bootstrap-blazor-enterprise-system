using Microsoft.AspNetCore.Components;
using PaasEnergy.SysEntity.MainSys;

namespace PaasEnergy.SysComponents.MainSys
{
    public partial class UserRoleSet:BaseEditorForm
    {
        [Parameter]
        public b_user Value { get; set; }

        protected List<b_role> DataT_b_enterprise_No;

        protected List<b_role> DataT_b_enterprise_Yes;


        protected List<SelectedItem> Items { get; set; } = new List<SelectedItem>();
        protected IEnumerable<SelectedItem> SelectedValue { get; set; } = new List<SelectedItem>();

        /// <summary> 
        /// 组件初始化 
        /// </summary> 
        /// <returns></returns> 
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            try
            {
                string sqlstrNo = "";
                string sqlstrYes = "";
                if (_StateProvider._LoginInfo.RoleDataIs)
                {
                    sqlstrNo = "Select * From b_role Where IsOk = 1 and ID_Sys=" +
                               _ID_Sys.ToString() + " and ID_Ent=" +
                               _ID_Ent.ToString() +
                               " and ID not in (Select ID_Role From b_user_role Where ID_User=" + Value.ID.ToString() +
                               ")";
                }
                else
                {
                    sqlstrNo = "Select * From b_role Where IsOk = 1 and ID_Sys=" +
                               _ID_Sys.ToString() + " and ID_Ent=" +
                               _ID_Ent.ToString() +
                               " and ID not in (Select ID_Role From b_user_role Where ID_User=" + Value.ID.ToString() +
                               ")";
                }

                sqlstrYes = "Select * From b_role Where IsOk =1 and ID_Sys=" +
                            _ID_Sys.ToString() + " and ID_Ent=" +
                            _ID_Ent.ToString() +
                            " and ID in (Select ID_Role From b_user_role Where ID_User=" + Value.ID.ToString() + ")";

                DataT_b_enterprise_No = EormClient_Main.ExecuteReader<b_role>(sqlstrNo).ToList();
                DataT_b_enterprise_Yes = EormClient_Main.ExecuteReader<b_role>(sqlstrYes).ToList();

                foreach (var item in DataT_b_enterprise_No)
                {
                    Items.Add(new SelectedItem(item.ID.ToString(), item.Rname));
                }
                foreach (var item in DataT_b_enterprise_Yes)
                {
                    Items.Add(new SelectedItem(item.ID.ToString(), item.Rname));
                }

                List<SelectedItem> SelectedValue_v = new List<SelectedItem>();
                foreach (var item in Items)
                {
                    foreach (var itemYes in DataT_b_enterprise_Yes)
                    {
                        if (item.Value == itemYes.ID.ToString())
                        {
                            SelectedValue_v.Add(item);
                            break;
                        }
                    }
                }

                SelectedValue = SelectedValue_v.ToList();
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }

        protected Task OnSelectedItemsChanged(IEnumerable<SelectedItem> items)
        {
            try
            {
                List<string> sqlstrList = new List<string>();
                sqlstrList.Add("Delete From `b_user_role` Where `ID_User`=" + Value.ID.ToString() +
                                " and ID_Role in (Select ID from b_role where ID_Sys=" +
                                _ID_Sys.ToString() + " and ID_Ent=" +
                                _ID_Ent.ToString() + ")");
                foreach (var item in items)
                {
                    sqlstrList.Add("Insert Into `b_user_role` (`ID_User`,`ID_Role`) Values(" +
                                     Value.ID.ToString() + "," + item.Value + ")");
                }

                EormClient_Main.ExecuteSql(sqlstrList);
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
                op.CloseDialogAsync();
            }
            return Task.CompletedTask;
        }
    }
}
