using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MySql.Data.MySqlClient;
using PaasEnergy.SysEntity.MainSys;

namespace PaasEnergy.SysComponents.MainSys
{
    public partial class SysAppEditor : BaseEditorForm
    {
        [Parameter]
        public b_sys Value { get; set; }

        [Parameter]
        public List<CascaderItem> DBLabel_items { get; set; } = [];

        protected async Task OnClickSave(EditContext context)
        {
            long Tsno = 0;
            try
            {
                SaveDatEvent sde = new SaveDatEvent();
                bool IsAdd = false;
                if (Value.ID == 0)
                {
                    IsAdd = true;
                }

                string WsID = "";
                if (IsAdd == false)
                {
                    WsID = " And ID !=" + Value.ID;
                }
                EormDataReader medr = EormClient_Main.ExecuteReader("Select 1 From `b_sys` Where `SysName`=@SysName" + WsID, new EormSqlParameter("SysName", Value.SysName.Trim()));
                if (medr.HasRows)
                {
                    _MsgBox.Show($"系统名称已经存在：{Value.SysName.Trim()}");
                    return;
                }

                string LanCol_SysName = "SysName";
                string LanCol_LabelTitle = "LabelTitle";

                switch (_StateProvider.NowLanguageType)
                {
                    case EormLanguageType.en_US:
                        LanCol_SysName = "`SysName_en_US`";
                        LanCol_LabelTitle = "`LabelTitle_en_US`";
                        break;
                }

                long ID_v = GetID();
                string sqlstr = $"INSERT INTO `b_sys` (`ID`,{LanCol_SysName},`DBLabel`,{LanCol_LabelTitle},`IsOk`,BootPageUrl,IsSinglePage) " +
                      $"VALUES({ID_v},@SysName,@DBLabel,@LabelTitle,@IsOk,@BootPageUrl,@IsSinglePage)";

                List<EormSqlParameter> sp_ = new List<EormSqlParameter>();
                sp_.Add(new EormSqlParameter("SysName", Value.SysName.Trim()));
                sp_.Add(new EormSqlParameter("DBLabel", Value.DBLabel));
                if (null == Value.LabelTitle || string.IsNullOrEmpty(Value.LabelTitle.Trim()))
                {
                    sp_.Add(new EormSqlParameter("LabelTitle", DBNull.Value));
                }
                else
                {
                    sp_.Add(new EormSqlParameter("LabelTitle", Value.LabelTitle.Trim()));
                }
                if (null == Value.BootPageUrl || string.IsNullOrEmpty(Value.BootPageUrl.Trim()))
                {
                    sp_.Add(new EormSqlParameter("BootPageUrl", DBNull.Value));
                }
                else
                {
                    sp_.Add(new EormSqlParameter("BootPageUrl", Value.BootPageUrl.Trim()));
                }
                sp_.Add(new EormSqlParameter("IsOk", Value.IsOk));
                sp_.Add(new EormSqlParameter("IsSinglePage", Value.IsSinglePage));

                CascaderItem dstx = new CascaderItem();
                foreach (CascaderItem itemdst in DBLabel_items)
                {
                    if (Convert.ToInt32(itemdst.Value) == Value.DBLabel)
                    {
                        dstx = itemdst;
                        break;
                    }
                }

                Value.DBLabelName = dstx.Value + " " + dstx.Text;

                if (IsAdd)
                {
                    Tsno = EormClient_Main.Transaction_Make();

                    EormClient_Main.ExecuteSql(Tsno, sqlstr, sp_.ToArray());

                    //初始化系统-----------------------------------------

                    string jurdef = "[{\"ID\":1,\"JurName\":\"显示\",\"JurEname\":\"Show\",\"SNO\":1},{\"ID\":2,\"JurName\":\"打开\",\"JurEname\":\"Open\",\"SNO\":2}]";

                    long idx = GetID();
                    sqlstr = "Insert Into `b_menu` (`ID`,`PID`,`ID_Sys`,`Levels`,`SNO`,`Names`,`IconName`,`Url`,`JurDef`,`ChildPath`) \r\n" +
                    $"Values({idx},0,{ID_v},1,9999,'系统管理','fas fa-computer',null,@JurDef,@ChildPath)";
                    EormClient_Main.ExecuteSql(Tsno, sqlstr, new EormSqlParameter("JurDef", jurdef),new EormSqlParameter("ChildPath",@$"0/{idx}/"));

                    long MenuID = GetID();
                    string sqlstr_instrt = "Insert Into `b_menu` (`ID`,`PID`,`ID_Sys`,`Levels`,`SNO`,`Names`,`IconName`,`Url`,`JurDef`,`ChildPath`) \r\n";
                    EormClient_Main.ExecuteSql(Tsno, sqlstr_instrt +
                  $"Values({MenuID},0,{ID_v},1,1,'首页','fas fa-house-crack',null,@JurDef,@ChildPath)",new EormSqlParameter("ChildPath", @$"0/{MenuID}/"));

                    MenuID = GetID();
                    EormClient_Main.ExecuteSql(Tsno, sqlstr_instrt +
                  $"Values({MenuID},{idx},{ID_v},2,1,'菜单编辑器','fas fa-map-location-dot','/SysPage/MainSys/SysMenuEdit',@JurDef,'')"
                  , new EormSqlParameter("ChildPath", @$"0/{idx}/{MenuID}/"));

                    MenuID = GetID();
                    EormClient_Main.ExecuteSql(Tsno, sqlstr_instrt +
                  $"Values({MenuID},{idx},{ID_v},2,2,'角色管理','fas fa-people-line','/SysPage/MainSys/SysRoleMg',@JurDef,@ChildPath)"
                  , new EormSqlParameter("ChildPath", @$"0/{idx}/{MenuID}/"));

                    MenuID = GetID();
                    EormClient_Main.ExecuteSql(Tsno, sqlstr_instrt +
                  $"Values({MenuID},{idx},{ID_v},2,3,'用户管理','fas fa-people-group','/SysPage/MainSys/UserMg',@JurDef,@ChildPath)"
                  , new EormSqlParameter("ChildPath", @$"0/{idx}/{MenuID}/"));

                    MenuID = GetID();
                    EormClient_Main.ExecuteSql(Tsno, sqlstr_instrt +
                  $"Values({MenuID},{idx},{ID_v},2,4,'应用系统管理','fas fa-dice-d20','/SysPage/MainSys/SysAppMg',@JurDef,@ChildPath)"
                  , new EormSqlParameter("ChildPath", @$"0/{idx}/{MenuID}/"));

                    MenuID = GetID();
                    EormClient_Main.ExecuteSql(Tsno, sqlstr_instrt +
                    $"Values({MenuID},{idx},{ID_v},2,5,'企业资料管理','fas fa-house-chimney-user','/SysPage/MainSys/SysEntMg',@JurDef,@ChildPath)"
                  , new EormSqlParameter("ChildPath", @$"0/{idx}/{MenuID}/"));

                    MenuID = GetID();
                    EormClient_Main.ExecuteSql(Tsno, sqlstr_instrt +
                    $"Values({MenuID},{idx},{ID_v},2,6,'数据角色管理','fas fa-users-between-lines','/SysPage/MainSys/SysRoleDataMg',@JurDef,@ChildPath)"
                  , new EormSqlParameter("ChildPath", @$"0/{idx}/{MenuID}/"));

                    EormClient_Main.ExecuteSql(Tsno, "Insert Into `b_enterprise_sys`(`ID_Ent`,`ID_Sys`) \r\n " +
                        $"Values({_ID_Ent},{ID_v})");

                    long ID_Role = GetID();
                    sqlstr =
"Insert Into `b_role` (`ID`,`ID_Sys`,`ID_Ent`,`Rname`,`IsSuper`) \r\n" +
$"Values({ID_Role},{ID_v}," + _ID_Ent + ",'平台超级角色',1)";
                    EormClient_Main.ExecuteSql(Tsno, sqlstr);

                    EormClient_Main.ExecuteSql(Tsno, "Insert Into `b_role_menu` (`ID_Role`,`ID_Menu`,`IsShow`,`JurValue`) \r\n" +
                "Select " + ID_Role.ToString() + ",A.ID,1,A.JurDef \r\n" +
                    "FROM `b_menu` A \r\n" +
                "WHERE A.`ID_Sys` = " + ID_v + " AND NOT EXISTS(SELECT * FROM b_role_menu B WHERE A.ID=B.ID_Menu AND B.ID_Role=" + ID_Role.ToString() + ") ", new EormSqlParameter("JurDef", jurdef));

                    EormClient_Main.ExecuteSql(Tsno, "Insert Into `b_user_role` (`ID_User`,`ID_Role`) \r\n" +
"Values(" + _ID_User.ToString() + "," + ID_Role.ToString() + ") ");

                    EormClient_Main.ExecuteSql(Tsno, "Insert Into `b_user_sys` (`ID_User`,`ID_Sys`) \r\n" +
"Values(" + _ID_User.ToString() + "," + ID_v + ") ");

                    EormClient_Main.Transaction_CommitClose(Tsno);

                    Value.ID = ID_v;
                    sde.SaveType = SaveDatType.Insert;
                }
                else
                {
                    sqlstr =
"Update `b_sys` \r\n" +
$"   Set {LanCol_SysName} = @SysName, \r\n" +
"       `DBLabel` = @DBLabel, \r\n" +
$"       {LanCol_LabelTitle} = @LabelTitle, \r\n" +
"       `BootPageUrl` = @BootPageUrl, \r\n" +
"       `IsSinglePage` = @IsSinglePage, \r\n" +
"       `IsOk` = @IsOk \r\n" +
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
