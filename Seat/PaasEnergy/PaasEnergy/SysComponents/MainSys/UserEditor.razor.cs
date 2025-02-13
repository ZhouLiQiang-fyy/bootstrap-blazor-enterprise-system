using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MySql.Data.MySqlClient;
using PaasEnergy.SysEntity.MainSys;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;

namespace PaasEnergy.SysComponents.MainSys
{
    public partial class UserEditor : BaseEditorForm
    {
        [Parameter]
        [NotNull]
        public b_user Value { get; set; }

        /// <summary> 
        /// 组件初始化 
        /// </summary> 
        /// <returns></returns> 
        protected override async Task OnInitializedAsync()
        {
            if (Value.ID == 0)
            {
                Value.UserNo = EormFun.GetRandomInt(DateTime.Now, "U");
            }
            await base.OnInitializedAsync();
        }

        protected async Task OnClickSave(EditContext context)
        {
            long Tsno = 0;
            try
            {
                SaveDatEvent sde = new SaveDatEvent();

                bool IsAdd;
                if (Value.ID == 0)
                {
                    IsAdd = true;
                }
                else
                {
                    IsAdd = false;
                }

                string sqlstr = "";
                if (IsAdd == false)
                {
                    sqlstr = " and ID != " + Value.ID.ToString();
                }

                int COT = 0;
                EormDataReader medr = EormClient_Main.ExecuteReader(
                    "Select COUNT(*) COT From `b_user` Where `LoginName`= @LoginName " + sqlstr + " LIMIT 1",
                    new EormSqlParameter("@LoginName", Value.LoginName.Trim()));
                COT = medr.ReadData<int>("COT");

                if (COT > 0)
                {
                    _MsgBox.Show("已存在登录名为[" + Value.LoginName + "]的登录用户！", AlertTypes.Warning);
                    return;
                }

                List<EormSqlParameter> sp_ = new List<EormSqlParameter>();

                sp_.AddRange(new EormSqlParameter[]
                {
                    new EormSqlParameter("UserNo", Value.UserNo.Trim()),
                    new EormSqlParameter("Uname", Value.Uname.Trim()),
                    new EormSqlParameter("LoginName", Value.LoginName.Trim()),
                    new EormSqlParameter("@Gender", Value.Gender),
                    new EormSqlParameter("@DataPower", Value.DataPower),
                    new EormSqlParameter("@IsDel", Value.IsDel),
                    new EormSqlParameter("@IsOneLogin", Value.IsOneLogin)
                });
                if (null == Value.EntName || string.IsNullOrEmpty(Value.EntName))
                {
                    sp_.Add(new EormSqlParameter("@EntName", DBNull.Value));
                }
                else
                {
                    sp_.Add(new EormSqlParameter("@EntName", Value.EntName.Trim()));
                }

                if (null == Value.Phone || string.IsNullOrEmpty(Value.Phone))
                {
                    sp_.Add(new EormSqlParameter("@Phone", DBNull.Value));
                }
                else
                {
                    sp_.Add(new EormSqlParameter("@Phone", Value.Phone.Trim()));
                }

                if (null == Value.EmailAcc || string.IsNullOrEmpty(Value.EmailAcc.Trim()))
                {
                    sp_.Add(new EormSqlParameter("@EmailAcc", DBNull.Value));
                }
                else
                {
                    sp_.Add(new EormSqlParameter("@EmailAcc", Value.EmailAcc.Trim()));
                }

                if (null == Value.IdCard || string.IsNullOrEmpty(Value.IdCard.Trim()))
                {
                    sp_.Add(new EormSqlParameter("@IdCard", DBNull.Value));
                }
                else
                {
                    sp_.Add(new EormSqlParameter("@IdCard", Value.IdCard.Trim()));
                }

                string lancol_Uname = "`Uname`";
                string lancol_EntName = "`EntName`";
                switch (_StateProvider.NowLanguageType)
                {
                    case EormLanguageType.en_US:
                        lancol_Uname = "`Uname_en_US`";
                        lancol_EntName = "`EntName_en_US`";
                        break;
                }
                if (IsAdd)
                {
                    Tsno = EormClient_Main.Transaction_Make();

                    long ID_User = GetID();

                    Value.access_token = Guid.NewGuid().ToString("N");
                    sp_.Add(new EormSqlParameter("Pws", EormFun.MD5EncryptTo32Byte(Value.Pws.Trim())));
                    sp_.Add(new EormSqlParameter("@access_token", Value.access_token));
                    sqlstr =
                        $"Insert Into `b_user` (ID,`UserNo`,{lancol_Uname},`LoginName`,`Pws`,`Gender`,`DataPower`,`IsDel`,{lancol_EntName},`Phone`,`EmailAcc`,`IdCard`,`access_token`,IsOneLogin) \r\n" +
                        $"Values({ID_User},@UserNo,@Uname,@LoginName,@Pws,@Gender,@DataPower,@IsDel,@EntName,@Phone,@EmailAcc,@IdCard,@access_token,@IsOneLogin) ";
                    EormClient_Main.ExecuteSql(Tsno, sqlstr, sp_.ToArray());

                    EormClient_Main.ExecuteSql(Tsno, "Insert Into `b_user_ent` (`ID_User`,`ID_Ent`)\r\n" +
                                                         $"Values({ID_User},{_ID_Ent})");

                    EormClient_Main.ExecuteSql(Tsno, "Insert Into `b_user_sys` (`ID_User`,`ID_Sys`)\r\n" +
                                                         $"Values({ID_User},{_ID_Sys})");

                    EormClient_Main.Transaction_Commite(Tsno);
                }
                else
                {
                    sqlstr =
                        "Update `b_user` \r\n" +
                        "   Set `UserNo` = @UserNo, \r\n" +
                        $"       {lancol_Uname} = @Uname, \r\n" +
                        "       `LoginName` = @LoginName, \r\n" +
                        "       `Gender` = @Gender, \r\n" +
                        "       `DataPower` = @DataPower, \r\n" +
                        "       `IsDel` = @IsDel, \r\n" +
                        "       `IsOneLogin` = @IsOneLogin, \r\n" +
                        $"       {lancol_EntName} = @EntName, \r\n" +
                        "       `Phone` = @Phone, \r\n" +
                        "       `EmailAcc` = @EmailAcc, \r\n" +
                        "       `IdCard` = @IdCard \r\n" +
                        " Where ID=@ID ";
                    sp_.Add(new EormSqlParameter("ID", Value.ID));
                    EormClient_Main.ExecuteSql(sqlstr, sp_.ToArray());
                }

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
