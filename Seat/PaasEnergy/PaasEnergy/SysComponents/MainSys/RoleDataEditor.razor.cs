using Microsoft.AspNetCore.Components.Forms;
using System.Runtime.Intrinsics.X86;
using static PaasEnergy.SysPages.MainSys.SysRoleDataMg;

namespace PaasEnergy.SysComponents.MainSys
{
    public partial class RoleDataEditor : BaseEditorForm
    {

        [Parameter]
        public List<b_role_data> role_dataList { get; set; }

        [Parameter]
        public b_role_data Value { get; set; }


        protected async Task OnClickSave(EditContext context)
        {
            try
            {
                if (Value.level == 0)
                {
                    if (Value.PID == 0)
                    {
                        Value.level = 1;
                    }
                    else
                    {
                        int Levels_v = role_dataList.Where(t => t.ID == Value.PID).FirstOrDefault().level;
                        Value.level = Levels_v + 1;
                    }
                }

                bool IsInsert = false;
                if (Value.ID == 0)
                {
                    IsInsert = true;
                }
                else
                {
                    Value.ChildPath = GetChildPath(Value.ID, Value.PID);
                }

                EormClient_Main.InsertableOrUp(Value);

                SaveDatEvent sde = new SaveDatEvent();
                if (IsInsert)
                {
                    EormClient_Main.Tracking(Value);
                    string ChildPath = GetChildPath(Value.ID, Value.PID);
                    Value.ChildPath = ChildPath;
                    EormClient_Main.InsertableOrUp(Value);

                    sde.SaveType = SaveDatType.Insert;
                }
                else
                {
                    sde.SaveType = SaveDatType.Update;
                }
                sde.Data = Value;

                await op.CloseDialogAsync();
                await EditSaveOk.InvokeAsync(sde);
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }
        private string GetChildPath(long ID, long PID)
        {
            string ChildPath = "";
            if (PID == 0)
            {
                ChildPath = $"0/{ID}/";
            }
            else
            {
                string sTemp = "";
                long sTempChd = PID;
                int counts = 0;
                while (sTempChd != 0)
                {
                    sTemp = sTempChd.ToString() + "/" + sTemp;
                    counts = role_dataList.Where(t => t.ID == sTempChd).Count();
                    if (counts == 0)
                    { sTempChd = 0; }
                    else
                    {
                        sTempChd = role_dataList.Where(t => t.ID == sTempChd).FirstOrDefault().PID;
                    }
                }
                ChildPath = $"0/{sTemp}{ID}/"; ;
            }
            return ChildPath;
        }
    }
}
