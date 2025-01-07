using Microsoft.AspNetCore.Components;
using PaasEnergy.SysEntity.MainSys;

namespace PaasEnergy.SysComponents.MainSys
{
    public partial class UserEntSet : BaseEditorForm
    {
        [Parameter]
        public b_user Value { get; set; }

        protected List<b_enterprise> DataT_b_enterprise_No;

        protected List<b_enterprise> DataT_b_enterprise_Yes;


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
                    sqlstrNo =
                        "Select * From b_enterprise Where ID not in (Select ID_Ent From b_user_ent Where ID_User=" +
                        Value.ID.ToString() + ")";
                }
                else
                {
                    sqlstrNo =
                        "Select * From b_enterprise Where ID not in (Select ID_Ent From b_user_ent Where ID_User=" +
                        Value.ID.ToString() + ")\r\n" +
                        $"AND ID IN (Select ID_Ent From b_user_ent Where ID_User={_ID_User})";
                }

                sqlstrYes = "Select * From b_enterprise Where ID in (Select ID_Ent From b_user_ent Where ID_User=" +
                            Value.ID.ToString() + ")";

                DataT_b_enterprise_No = EormClient_Main.ExecuteReader<b_enterprise>(sqlstrNo).ToList();
                DataT_b_enterprise_Yes = EormClient_Main.ExecuteReader<b_enterprise>(sqlstrYes).ToList();

                foreach (var item in DataT_b_enterprise_No)
                {
                    Items.Add(new SelectedItem(item.ID.ToString(), item.EnterpriseName));
                }
                foreach (var item in DataT_b_enterprise_Yes)
                {
                    Items.Add(new SelectedItem(item.ID.ToString(), item.EnterpriseName));
                }

                List<SelectedItem> SelectedValue_v = new List<SelectedItem>();
                foreach (var item in Items)
                {
                    foreach (var itemYes in DataT_b_enterprise_Yes)
                    {
                        if (item.Value==itemYes.ID.ToString())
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
                sqlstrList.Add("Delete From `b_user_ent` Where `ID_User`=" + Value.ID.ToString() +
                               " and ID_Ent in (Select ID_Ent from b_enterprise_sys where ID_Sys=" +
                               _ID_Sys.ToString() + ")");
                foreach (var item in items)
                {
                    sqlstrList.Add("Insert Into `b_user_ent` (`ID_User`,`ID_Ent`) Values(" +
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
