using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace PaasEnergy.SysEntity.MainSys
{
    public class b_user
    {
        /// <summary> 
        ///  
        /// </summary> 
        [Column("b_user.ID")]
        public long ID { get; set; }

        /// <summary> 
        /// 用户编号 
        /// </summary> 
        [Column("b_user.UserNo"), Display(Name = "编号"), Required(ErrorMessage = "请输入用户编号")]
        public string UserNo { get; set; }

        /// <summary> 
        /// 姓名 
        /// </summary> 
        [Column("b_user.Uname"), Display(Name = "姓名"), Required(ErrorMessage = "请输入姓名")]
        public string Uname { get; set; }

        /// <summary> 
        /// 登录名 
        /// </summary> 
        [Column("b_user.LoginName"), Display(Name = "登录名"), Required(ErrorMessage = "请输入登录名")]
        public string LoginName { get; set; }

        /// <summary> 
        /// 密码 
        /// </summary> 
        [Column("b_user.Pws"), Display(Name = "密码"), Required(ErrorMessage = "请输入密码")]
        public string Pws { get; set; }

        /// <summary> 
        /// 删除标记 
        /// </summary> 
        [Column("b_user.IsDel"), Display(Name = "删除")]
        public bool IsDel { get; set; }

        /// <summary> 
        /// 企业名 
        /// </summary> 
        [Column("b_user.EntName"), Display(Name = "企业名")]
        public string EntName { get; set; }

        /// <summary> 
        /// 手机号码 
        /// </summary> 
        [Column("b_user.Phone"), Display(Name = "手机号"),Phone(ErrorMessage ="手机号码格式错误")]
        public string Phone { get; set; }

        /// <summary> 
        /// 邮箱 
        /// </summary> 
        [Column("b_user.EmailAcc"), Display(Name = "邮箱"),EmailAddress(ErrorMessage ="邮箱地址格式错误")]
        public string EmailAcc { get; set; }

        /// <summary> 
        /// 身份证 
        /// </summary> 
        [Column("b_user.IdCard"), Display(Name = "身份证"), EormIdCard(DataType.PostalCode,ErrorMessage ="身份证号码格式错误")]
        public string IdCard { get; set; }

        /// <summary> 
        /// [枚举值]性别 [1 男 2 女 3 未知] 
        /// </summary> 
        [Column("b_user.Gender"), Display(Name = "性别"), Required(ErrorMessage = "请选择性别")]
        public int Gender { get; set; }

        /// <summary> 
        /// [枚举名]性别 [1 男 2 女 3 未知] 
        /// </summary> 
        [Column("b_user.Gender"), Display(Name = "性别")]
        public string GenderName { get; set; }

        /// <summary> 
        /// 令牌 
        /// </summary> 
        [Column("b_user.access_token"), Display(Name = "令牌")]
        public string access_token { get; set; }

        /// <summary> 
        /// [枚举值]数据权限：[1 同级/下级 2 同级 3 下级 4 全部 5 自己 6 所在同级/下级] 
        /// </summary> 
        [Column("b_user.DataPower"), Display(Name = "数据权限"), Required(ErrorMessage = "请选择数据权限")]
        public int DataPower { get; set; }

        /// <summary> 
        /// [枚举名]数据权限：[1 同级/下级 2 同级 3 下级 4 全部 5 自己 6 所在同级/下级] 
        /// </summary> 
        [Column("b_user.DataPower"), Display(Name = "数据权限")]
        public string DataPowerName { get; set; }

        /// <summary> 
        /// 是否单点登录 
        /// </summary> 
        [Column("b_user.IsOneLogin"), Display(Name = "单点")]
        public bool IsOneLogin { get; set; }

        /// <summary> 
        /// 是否开发人员 
        /// </summary> 
        [Column("b_user.IsProgrammer"), Display(Name = "是否开发人员")]
        public bool IsProgrammer { get; set; }

        /// <summary> 
        /// [枚举值]是否审核：[ 1 待审核 2 审核通过 3 审核不通过 ] 
        /// </summary> 
        [Display(Name = "是否审核"), Required(ErrorMessage = "请选择是否审核")]
        public int IsCheck { get; set; }

        /// <summary> 
        /// [枚举名]是否审核：[ 1 待审核 2 审核通过 3 审核不通过 ] 
        /// </summary> 
        [Display(Name = "是否审核")]
        public string IsCheckName { get; set; }

        /// <summary> 
        /// 是否启用 0 未启用 1 已启用 
        /// </summary> 
        [Column("b_user.IsEnable"), Display(Name = "是否启用")]
        public bool IsEnable { get; set; }
    }
}
