using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components;
using PaasEnergy.SysEntity.MainSys;
using System.Diagnostics.CodeAnalysis;
using MySql.Data.MySqlClient;
using ZstdSharp.Unsafe;

namespace PaasEnergy.SysComponents.MainSys
{
    public partial class EnterpriseEditor:BaseEditorForm
    {
        [Parameter]
        [NotNull]
        public b_enterprise Value { get; set; }

        protected async Task OnClickSave(EditContext context)
        {
            long Tsno = 0;

            try
            {
                SaveDatEvent sde = new SaveDatEvent();

                bool IsAdd_b_enterprise=false;
                if (Value.ID==0)
                {
                    IsAdd_b_enterprise=true;
                }


                string sqlstr;

                int COT = 0;
                if (IsAdd_b_enterprise)
                {
                    sqlstr = "Select COUNT(*) COT From `b_enterprise` Where `EnterpriseName`= @EnterpriseName   LIMIT 1";
                }
                else
                {
                    sqlstr = "Select COUNT(*) COT From `b_enterprise` Where `EnterpriseName`= @EnterpriseName and ID != " + Value.ID.ToString() + "  LIMIT 1";
                }
                EormDataReader medr = EormClient_Main.ExecuteReader(sqlstr, new EormSqlParameter("EnterpriseName", Value.EnterpriseName.Trim()));
                COT = medr.ReadData<int>("COT");

                if (COT > 0)
                {
                    _MsgBox.Show("已存在此名的企业：" + Value.EnterpriseName.Trim());
                    return;
                }

                List<EormSqlParameter> sp_ = new List<EormSqlParameter>();
                sp_.Add(new EormSqlParameter("EnterpriseName", Value.EnterpriseName.Trim()));
                sp_.Add(new EormSqlParameter("EntLogo", Value.EntLogo));
                sp_.Add(new EormSqlParameter("IsOk", Value.IsOk));
                sp_.Add(new EormSqlParameter("IsShowLogo", Value.IsShowLogo));


                string lancon_EnterpriseName = "`EnterpriseName`";
                switch (_StateProvider.NowLanguageType)
                {
                    case EormLanguageType.en_US:
                        lancon_EnterpriseName = "`EnterpriseName_en_US`";
                        break;
                }

                if (IsAdd_b_enterprise)
                {
                    Tsno = EormClient_Main.Transaction_Make();

                    long ID_Enterprise = GetID();
                    sqlstr = $"INSERT INTO `b_enterprise` (`ID`,`IsOk`,{lancon_EnterpriseName},`EntLogo`,IsShowLogo) " +
                      $"VALUES({ID_Enterprise},@IsOk,@EnterpriseName,@EntLogo,@IsShowLogo); SELECT LAST_INSERT_ID() AS ID";
                    EormClient_Main.ExecuteSql(Tsno, sqlstr, sp_.ToArray());

                    sqlstr = "Insert Into `b_user_ent` (`ID_User`,`ID_Ent`,`IsDef`)\r\n" +
                        $"Values({_ID_User},{ID_Enterprise},0)";

                    EormClient_Main.ExecuteSql(Tsno, sqlstr);

                    EormClient_Main.Transaction_CommitClose(Tsno);

                    sde.SaveType= SaveDatType.Insert;
                }
                else
                {
                    sqlstr =
"Update `b_enterprise` \r\n" +
"   Set `IsOk` = @IsOk, \r\n" +
$"       {lancon_EnterpriseName} = @EnterpriseName, \r\n" +
"       `EntLogo` = @EntLogo,`IsShowLogo`=@IsShowLogo \r\n" +
" Where ID=" + Value.ID;

                    EormClient_Main.ExecuteSql(sqlstr, sp_.ToArray());
                    sde.SaveType = SaveDatType.Update;
                }

                sde.Data = Value;
                await op.CloseDialogAsync();
                await EditSaveOk.InvokeAsync(sde);
            }
            catch (Exception ex)
            {
                EormClient_Main.Transaction_RollbackClose(Tsno);
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }
    }
}
