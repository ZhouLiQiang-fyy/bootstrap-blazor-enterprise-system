using Microsoft.AspNetCore.Components;
using PaasEnergy.SysEntity.MainSys;
using PaasEnergy.SysEntity;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components.Forms;
using MySql.Data.MySqlClient;

namespace PaasEnergy.SysComponents.MainSys
{
    public partial class RoleEditor:BaseEditorForm
    {
        [Parameter]
        [NotNull]
        public b_role Value { get; set; }

        protected async Task OnClickSave(EditContext context)
        {
            try
            {
                string sqlstr = "";

                bool IsInsert = false;
                if (Value.ID == 0)
                {
                    sqlstr = "Select COUNT(*) COT From `b_role` Where  ID_Sys=" + _ID_Sys.ToString() +
                             " and ID_Ent=" + _ID_Ent.ToString() + " and `Rname`= @Rname  LIMIT 1";
                    IsInsert = true;
                }
                else
                {
                    sqlstr = "Select COUNT(*) COT From `b_role` Where ID_Sys=" + _ID_Sys.ToString() +
                             " and ID_Ent=" + _ID_Ent.ToString() + " and `Rname`= @Rname AND ID != " + Value.ID.ToString() + "  LIMIT 1";
                }

                EormDataReader medr = EormClient_Main.ExecuteReader(sqlstr, new EormSqlParameter("Rname", Value.Rname.Trim()));
                int COT = medr.ReadData<int>("COT");

                if (COT > 0)
                {
                    _MsgBox.Show("已存在名为[" + Value.Rname + "]的角色！");
                    return;
                }

                if (IsInsert)
                {
                    Value.IsOk = true;
                    Value.ID_Ent=_ID_Ent;
                    Value.ID_Sys=_ID_Sys;
                }

                EormClient_Main.InsertableOrUp(Value);

                SaveDatEvent sde = new SaveDatEvent();
                if (IsInsert)
                {
                    sqlstr = "Insert Into `b_role_menu` (`ID_Role`,`ID_Menu`,`IsShow`,`JurValue`) \r\n" +
                    "Select " + Value.ID.ToString() + ",A.ID,1,A.JurDef \r\n" +
                    "FROM `b_menu` A \r\n" +
                    "WHERE A.`ID_Sys` = " + _ID_Sys.ToString() + " AND NOT EXISTS(SELECT * FROM b_role_menu B WHERE A.ID=B.ID_Menu AND B.ID_Role=" + Value.ID.ToString() + ") ";

                    EormClient_Main.ExecuteSql(sqlstr);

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
    }
}
