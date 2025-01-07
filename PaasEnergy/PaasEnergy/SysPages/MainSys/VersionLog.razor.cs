using MySqlX.XDevAPI.Common;
using PaasEnergy.SysComponents.MainSys;
using PaasEnergy.SysEntity;
using System.ComponentModel.DataAnnotations;
using System.Runtime.ConstrainedExecution;
using System.Xml.Linq;

namespace PaasEnergy.SysPages.MainSys
{
    public partial class VersionLog
    {
        protected List<Entity_b_verinfo> VerInfoList = new List<Entity_b_verinfo>();
        protected List<Entity_b_verinfo_ext> VerInfoExtList = new List<Entity_b_verinfo_ext>();

        protected List<TimelineItem> TimelineItemList = new List<TimelineItem>();

        /// <summary>
        /// 组件初始化
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            ReadData();
        }

        private void ReadData()
        {
            try
            {
                TimelineItemList.Clear();
                VerInfoList = EormClient_Main.QueryableList<Entity_b_verinfo>().ToList();
                if (VerInfoList.Count == 0)
                {
                    var newVer = CreateVerInfo();
                    VerInfoList.Add(newVer);
                }

                VerInfoExtList = EormClient_Main.QueryableList<Entity_b_verinfo_ext>().ToList();

                foreach (var ver in VerInfoList)
                {
                    TimelineItem tli = new TimelineItem();
                    if (string.IsNullOrEmpty(ver.VerSno))
                    {
                        ver.IsEdit = true;
                        tli.Color = Color.Info;
                        tli.Content = $"未定版 创建时间：{ver.CreateDate.ToString("yyyy-MM-dd HH:mm")}";
                    }
                    else
                    {
                        tli.Color = Color.Success;
                        tli.Content = $"版本：{ver.VerSno} 定版时间：{ver.MakeVerDate.ToString("yyyy-MM-dd HH:mm")}";
                    }


                    var VerInfo = VerInfoExtList.Where(t => t.ID_VerInfo == ver.ID).ToList();

                    tli.Component = BootstrapDynamicComponent.CreateComponent<VersionInfo>(new Dictionary<string, object?>
                    {
                        [nameof(VersionInfo.Verinfo_Ext)] = VerInfo,
                        [nameof(VersionInfo.IsEdit)] = ver.IsEdit,
                        [nameof(VersionInfo.Title)] = tli.Content,
                        [nameof(VersionInfo.Verinfo)] = ver,
                        [nameof(VersionInfo._MsgBox)] = _MsgBox,
                        [nameof(VersionInfo.EormClient_Main)] = EormClient_Main,
                        [nameof(VersionInfo.EormClient_Current)] = EormClient_Current,
                        [nameof(VersionInfo._ID_Sys)] = _ID_Sys,
                        [nameof(VersionInfo.OnVerMakeOK)] = EventCallback.Factory.Create(this, OnVerMakeOK)
                    });

                    TimelineItemList.Add(tli);
                }
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }

        /// <summary>
        /// 定版成功事件
        /// </summary>
        /// <returns></returns>
        protected async Task OnVerMakeOK()
        {
            ReadData();
            await InvokeAsync(StateHasChanged);
        }

        protected Entity_b_verinfo CreateVerInfo()
        {
            Entity_b_verinfo verinfo = new Entity_b_verinfo();
            verinfo.ID = GetID();
            verinfo.CreateDate = DateTime.Now;

            EormClient_Main.Insertable(verinfo);

            return verinfo;
        }

        #region 实例

        /// <summary>
        /// 版本日志表
        /// </summary>
        [Table("b_verinfo")]
        public class Entity_b_verinfo
        {

            /// <summary>
            ///
            /// </summary>
            [Column("b_verinfo.ID")]
            public long ID { get; set; }

            /// <summary>
            /// 版本号
            /// </summary>
            [Column("b_verinfo.VerSno"), Display(Name = "版本号")]
            public string VerSno { get; set; }

            /// <summary>
            /// 创建时间
            /// </summary>
            [Column("b_verinfo.CreateDate"), Display(Name = "创建时间"), Required(ErrorMessage = "请输入创建时间"), OrderBy(1, OrderByTypeEnum.DESC)]
            public DateTime CreateDate { get; set; }

            /// <summary>
            /// 定版时间
            /// </summary>
            [Column("b_verinfo.MakeVerDate"), Display(Name = "定版时间")]
            public DateTime MakeVerDate { get; set; }

            /// <summary>
            /// 是否编辑版本
            /// </summary>
            public bool IsEdit { get; set; }
        }


        /// <summary>
        /// 版本日志明细表
        /// </summary>
        [Table("b_verinfo_ext")]
        public class Entity_b_verinfo_ext
        {

            /// <summary> 
            ///  
            /// </summary> 
            [Column("b_verinfo_ext.ID")]
            public long ID { get; set; }

            /// <summary> 
            ///  
            /// </summary> 
            [Column("b_verinfo_ext.ID_VerInfo"), Required(ErrorMessage = "请输入ID_VerInfo")]
            public long ID_VerInfo { get; set; }

            /// <summary> 
            /// 序号 
            /// </summary> 
            [Column("b_verinfo_ext.SNO"), Display(Name = "序号"), Required(ErrorMessage = "请输入序号")]
            public int SNO { get; set; }

            /// <summary> 
            /// 创建时间 
            /// </summary> 
            [Column("b_verinfo_ext.CreateDate"), Display(Name = "创建时间"), Required(ErrorMessage = "请输入创建时间")]
            public DateTime CreateDate { get; set; }

            /// <summary> 
            /// 内容 
            /// </summary> 
            [Column("b_verinfo_ext.Description"), Display(Name = "内容"), Required(ErrorMessage = "请输入内容")]
            public string Description { get; set; }

            /// <summary>
            /// 是否状态
            /// </summary>
            public bool IsEdit { get; set; }
        }


        /// <summary>
        /// 系统配置表
        /// </summary>
        [Table("s_sys_config")]
        public class Entity_s_sys_config
        {

            /// <summary> 
            ///  
            /// </summary> 
            [Column("s_sys_config.ID")]
            public int ID { get; set; }

            /// <summary> 
            /// 值 
            /// </summary> 
            [Column("s_sys_config.ValStr"), Display(Name = "值")]
            public string ValStr { get; set; }

            /// <summary> 
            /// 说明 
            /// </summary> 
            [Column("s_sys_config.Description"), Display(Name = "说明")]
            public string Description { get; set; }
        }

        #endregion 实例

        #region 升级

        protected void OnUpgradation()
        {
            string errorInfo = "";
            try
            {
                #region 升级主系统 主系统版本应该大于或等于各系统的最大版本值 
                errorInfo = "升级主系统";
                foreach (var db in _EormDbMg.Get_AllEormClient())
                {
                    try
                    {
                        db._EormClient.ExecuteSql("CREATE TABLE IF NOT EXISTS `s_sys_config` (\r\n  " +
                            "`ID` int NOT NULL,\r\n  " +
                            "`ValStr` varchar(255) NULL COMMENT '值',\r\n  " +
                            "`Description` varchar(255) NULL COMMENT '说明',\r\n  " +
                            "PRIMARY KEY (`ID`)\r\n" +
                            ") COMMENT = '系统配置表';");

                        List<Entity_s_sys_config> SysCfgList = new List<Entity_s_sys_config>()
                        {
                            new Entity_s_sys_config(){ ID=1, ValStr="0.000000.000",Description="当前系统版本号"},
                            new Entity_s_sys_config(){ ID=2, ValStr="1",Description="版本序号值"},
                        };
                        // new Entity_s_sys_config(){ ID=, ValStr="",Description=""},
                        db._EormClient.InsertableOrUp_IsData<Entity_s_sys_config>(SysCfgList);
                    }
                    catch (Exception ex)
                    {
                        EormFun.WriteLine("升级主系统 创建系统配置信息出错：" + ex.Message);
                        _MsgBox.Show("升级主系统 创建系统配置信息出错：" + ex.Message, AlertTypes.Error);
                    }
                }
                #endregion 升级主系统

                errorInfo = "升级拆车系统";
                Upgradation_DismantlingTheCar();

                _MsgBox.Show("升级完成或无需升级！", AlertTypes.Success);
            }
            catch (Exception ex)
            {
                _MsgBox.Show(errorInfo + ex.Message, AlertTypes.Error);
            }
        }

        /// <summary>
        /// 升级拆车系统
        /// </summary>
        private void Upgradation_DismantlingTheCar()
        {
           string errorInfo = "升级拆车系统";
            try
            {
                string Ver = "0.000000.000";
                var db = _EormDbMg.Get_EormClient(DBLabel.DismantlingTheCar);

                //读取版本值
                try
                {
                    var VerRead = db.ExecuteReader("Select ValStr from `s_sys_config` Where ID=1");
                    string verstr = VerRead.ReadData<string>("ValStr");
                }
                catch (Exception ex)
                {
                    EormFun.WriteLine("升级拆车系统 读取版本值：" + ex.Message);
                }

                if (Ver == "")
                {
                    //Ver = "";
                    //db.ExecuteSql($"update `s_sys_config` set ValStr = '{Ver}'");
                }

                if (_StateProvider._LoginInfo.DBLabel==(int)DBLabel.DismantlingTheCar)
                { _StateProvider.SysVer = Ver; }
              
            }
            catch (Exception ex)
            {
                _MsgBox.Show(errorInfo + ex.Message, AlertTypes.Error);
            }
        }

        /// <summary>
        /// 升级模板
        /// </summary>
        private void Upgradation_Model()
        {
            string errorInfo = "升级模板";
            try
            {
                string Ver = "0.000000.000";
                var db = _EormDbMg.Get_EormClient(DBLabel.DismantlingTheCar);

                //读取版本值
                try
                {
                    var VerRead = db.ExecuteReader("Select ValStr from `s_sys_config` Where ID=1");
                    string verstr = VerRead.ReadData<string>("ValStr");
                }
                catch (Exception ex)
                {
                    EormFun.WriteLine("升级模板 读取版本值：" + ex.Message);
                }

                if (Ver == "")
                {
                    //Ver = "";
                    //db.ExecuteSql($"update `s_sys_config` set ValStr = '{Ver}'");
                }

                if (_StateProvider._LoginInfo.DBLabel == (int)DBLabel.DismantlingTheCar)
                { _StateProvider.SysVer = Ver; }
            }
            catch (Exception ex)
            {
                _MsgBox.Show(errorInfo + ex.Message, AlertTypes.Error);
            }
        }

        #endregion 升级
    }
}
