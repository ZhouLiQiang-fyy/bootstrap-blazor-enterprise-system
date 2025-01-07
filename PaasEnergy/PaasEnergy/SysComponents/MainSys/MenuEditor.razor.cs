using EntityOrm.DB;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MySql.Data.MySqlClient;
using PaasEnergy.SysEntity;
using PaasEnergy.SysEntity.MainSys;
using System.Diagnostics.CodeAnalysis;

namespace PaasEnergy.SysComponents.MainSys
{
    public partial class MenuEditor:BaseEditorForm
    {
        private b_menu Value_;
        /// <summary>
        /// 选择的菜单数据
        /// </summary>
        [Parameter]
        [NotNull]
        public SysEntity.MainSys.b_menu? Value
        {
            get { return Value_; }
            set
            {
                Value_ = value;
            }
        }

        /// <summary>
        /// 选择父级菜单的菜单数据
        /// </summary>
        [Parameter]
        public List<b_menu>? MenusList { get; set; }

        protected async Task OnClickSave(EditContext context)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Value.IconName))
                {
                    throw new Exception("请选择图标！");
                }

                if (Value.ID_Sys == 0)
                {
                    Value.ID_Sys = _ID_Sys;
                }
                if (Value.Levels == 0)
                {
                    if (Value.PID == 0)
                    {
                        Value.Levels = 1;
                    }
                    else
                    {
                        int Levels_v = MenusList.Where(t => t.ID == Value.PID).FirstOrDefault().Levels;
                        Value.Levels = Levels_v + 1;
                    }
                }
                if (Value.SNO == 0)
                {
                    int count_v = MenusList.Where(t => t.PID == Value.PID).Count();
                    Value.SNO = count_v + 1;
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
                    string sqlstr = "Insert Into `b_role_menu` (`ID_Role`,`ID_Menu`,`IsShow`,`JurValue`) \r\n" +
                             "Select A.ID," + Value.ID.ToString() + ",1,@JurDef \r\n" +
                             "FROM `b_role` A \r\n" +
                             "WHERE A.`ID_Sys` = " + _ID_Sys.ToString() + " AND NOT EXISTS(SELECT * FROM b_role_menu B WHERE A.ID=B.ID_Role AND B.ID_Menu=" + Value.ID.ToString() + ") ";
                    EormClient_Main.ExecuteSql(sqlstr, new EormSqlParameter("JurDef", Value.JurDef));

                    sqlstr = "Insert Into `b_role_menu` (`ID_Role`,`ID_Menu`,`IsShow`,`JurValue`) \r\n" +
                     "Select A.ID," + Value.ID.ToString() + ",1,@JurDef \r\n" +
                     "FROM `b_role` A \r\n" +
                     "WHERE A.`ID_Sys` = " + _ID_Sys.ToString() + " AND NOT EXISTS(SELECT * FROM b_role_menu B WHERE A.ID=B.ID_Role AND B.ID_Menu=" + Value.ID.ToString() + ") ";
                    EormClient_Main.ExecuteSql(sqlstr, new EormSqlParameter("JurDef", Value.JurDef));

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
                    counts = MenusList.Where(t => t.ID == sTempChd).Count();
                    if (counts == 0)
                    { sTempChd = 0; }
                    else
                    {
                        sTempChd = MenusList.Where(t => t.ID == sTempChd).FirstOrDefault().PID;
                    }
                }
                ChildPath = $"0/{sTemp}{ID}/"; ;
            }
            return ChildPath;
        }

    }
}
