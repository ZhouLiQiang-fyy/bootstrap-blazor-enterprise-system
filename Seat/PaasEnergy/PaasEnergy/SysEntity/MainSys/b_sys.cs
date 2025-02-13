using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace PaasEnergy.SysEntity.MainSys
{

    /// <summary>
    /// 系统目录
    /// </summary>
    [Table("b_sys")]
    public class b_sys
    {
        /// <summary> 
        ///  
        /// </summary> 
        [Column("b_sys.ID"), Required(ErrorMessage = "请输入")]
        public long ID { get; set; }

        /// <summary> 
        /// 系统名 
        /// </summary> 
        [Column("b_sys.SysName"), Display(Name = "系统名"), Required(ErrorMessage = "请输入系统名")]
        public string SysName { get; set; }

        /// <summary> 
        /// 数据库连接标签 
        /// </summary> 
        [Column("b_sys.DBLabel"), Display(Name = "库标签"), Required(ErrorMessage = "请输入数据库连接标签")]
        public int DBLabel { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Display(Name = "库标签")]
        public string DBLabelName {  get; set; }

        /// <summary> 
        /// 说明 
        /// </summary> 
        [Column("b_sys.LabelTitle"), Display(Name = "说明")]
        public string LabelTitle { get; set; }

        /// <summary> 
        /// 是否有效 
        /// </summary> 
        [Column("b_sys.IsOk"), Display(Name = "有效")]
        public bool IsOk { get; set; }

        /// <summary> 
        /// 不能删除 
        /// </summary> 
        [Column("b_sys.IsNoDel"), Display(Name = "不能删除")]
        public bool IsNoDel { get; set; }

        /// <summary> 
        /// 启动页地址 
        /// </summary> 
        [Column("b_sys.BootPageUrl"), Display(Name = "启动页地址")]
        public string BootPageUrl { get; set; }

        /// <summary> 
        /// 是否单页模式 
        /// </summary> 
        [Column("b_sys.IsSinglePage"), Display(Name = "单页")]
        public bool IsSinglePage { get; set; }
    }

}
