using Microsoft.AspNetCore.Components;
using PaasEnergy.SysEntity.MainSys;

namespace PaasEnergy.SysComponents.MainSys
{
    public partial class EntSetSys:BaseEditorForm
    {
        [Parameter]
        public b_enterprise Value { get; set; }

        protected List<b_sys> DataT_b_enterprise_No;

        protected List<b_sys> DataT_b_enterprise_Yes;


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
                    sqlstrNo = "Select * From b_sys Where ID not in (Select ID_Sys From b_enterprise_sys Where ID_Ent=" + Value.ID.ToString() + ")";
                }
                else
                {
                    sqlstrNo = "Select * From b_sys Where ID not in (Select ID_Sys From b_enterprise_sys Where ID_Ent=" + Value.ID.ToString() + ") \r\n " +
                        "AND ID IN (Select ID_Sys From b_user_sys Where ID_User=" + _ID_User + ")";
                }

                sqlstrYes = "Select * From b_sys Where ID in (Select ID_Sys From b_enterprise_sys Where ID_Ent=" + Value.ID.ToString() + ")";

                DataT_b_enterprise_No = EormClient_Main.ExecuteReader<b_sys>(sqlstrNo).ToList();
                DataT_b_enterprise_Yes = EormClient_Main.ExecuteReader<b_sys>(sqlstrYes).ToList();

                foreach (var item in DataT_b_enterprise_No)
                {
                    Items.Add(new SelectedItem(item.ID.ToString(), item.SysName));
                }
                foreach (var item in DataT_b_enterprise_Yes)
                {
                    Items.Add(new SelectedItem(item.ID.ToString(), item.SysName));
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
                sqlstrList.Add("Delete From `b_enterprise_sys` Where `ID_Ent`=" + Value.ID.ToString());
                foreach (var item in items)
                {
                    sqlstrList.Add("Insert Into `b_enterprise_sys` (`ID_Ent`,`ID_Sys`) Values(" + Value.ID.ToString() + "," + item.Value + ")");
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
