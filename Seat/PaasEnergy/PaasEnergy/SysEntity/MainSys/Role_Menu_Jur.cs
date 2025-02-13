using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace PaasEnergy.SysEntity.MainSys
{
    /// <summary>
    /// 角色菜单权限
    /// </summary>
    public class Role_Menu_Jur
    {
        /// <summary> 
        ///  
        /// </summary> 
        [TreeDataID]
        public long ID { get; set; }

        /// <summary> 
        /// 父ID 
        /// </summary>
        [TreeDataPID, EormIsIgnoreNull]
        public long PID { get; set; }

        /// <summary> 
        /// 角色ID 
        /// </summary> 
        public long ID_Role { get; set; }

        /// <summary> 
        /// 级数 
        /// </summary> 
        public int Levels { get; set; } = 1;

        /// <summary> 
        /// 序号 
        /// </summary> 
        [Display(Name = "序号")]
        [Required(ErrorMessage = "请输入序号")]
        public int SNO { get; set; }

        /// <summary> 
        /// 名称 
        /// </summary> 
        [Display(Name = "菜单名称"), TreeDataMainText]
        [Required(ErrorMessage = "请输入菜单名称")]

        public string Names { get; set; }

        /// <summary> 
        /// 图标名 
        /// </summary> 
        [Display(Name = "图标"), TreeDataIco]
        [Required(ErrorMessage = "请选择图标")]
        public string IconName { get; set; }

        /// <summary> 
        /// 跳转路径 
        /// </summary> 
        [Display(Name = "地址")]
        public string Url { get; set; }

        /// <summary> 
        /// 节点路径 
        /// </summary> 
        public string ChildPath { get; set; }

        /// <summary> 
        /// 定义的权限json格式 
        /// </summary> 
        [Display(Name = "定义的权限")]
        public string JurDef { get; set; }

        /// <summary> 
        /// 设置的权限json格式 
        /// </summary> 
        [Display(Name = "设置的权限")]
        public string JurValue { get; set; }

        /// <summary> 
        /// 是否显示
        /// </summary> 
        [Display(Name = "显示")]
        public bool IsShow { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool HasChildren { get; set; }

        /// <summary>
        /// 权限
        /// </summary>
        [Display(Name = "权限")]
        public List<Me_jure_num_show> BulidList { get; set; }
    }
}
