using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace PaasEnergy.SysEntity.MainSys
{

    /// <summary>
    /// 企业表
    /// </summary>
    [Table("b_enterprise")]
    public class b_enterprise
    {

        /// <summary> 
        ///  
        /// </summary> 
        [Column("b_enterprise.ID")]
        public long ID { get; set; }

        /// <summary> 
        /// 是否有效 
        /// </summary> 
        [Column("b_enterprise.IsOk"), Display(Name = "有效")]
        public bool IsOk { get; set; }

        /// <summary> 
        /// 企业名称 
        /// </summary> 
        [Column("b_enterprise.EnterpriseName"), Display(Name = "企业名称"), Required(ErrorMessage = "请输入企业名称")]
        public string EnterpriseName { get; set; }

        /// <summary> 
        /// Logo地址 
        /// </summary> 
        [Column("b_enterprise.EntLogo"), Display(Name = "Logo地址")]
        public string EntLogo { get; set; }

        /// <summary> 
        /// 是否可以删除 
        /// </summary> 
        [Column("b_enterprise.IsDel"), Display(Name = "是否可以删除")]
        public bool IsDel { get; set; }

        /// <summary> 
        /// 是否显示Logo 
        /// </summary> 
        [Column("b_enterprise.IsShowLogo"), Display(Name = "显示Logo")]
        public bool IsShowLogo { get; set; }
    }

}
