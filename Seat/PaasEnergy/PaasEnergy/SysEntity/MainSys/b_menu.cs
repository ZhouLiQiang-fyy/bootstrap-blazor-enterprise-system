using EntityOrm.DbObj;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace PaasEnergy.SysEntity.MainSys
{
	/// <summary>
	/// 菜单数据
	/// </summary>
	public class b_menu
	{
		/// <summary> 
		///  
		/// </summary> 
		[TreeDataID]
		public long ID { get; set; }

		/// <summary> 
		/// 父ID 
		/// </summary>
		[TreeDataPID,EormIsIgnoreNull]
        public long PID { get; set; }

        /// <summary> 
        /// 系统ID 
        /// </summary> 
        public Int64 ID_Sys { get; set; }

        /// <summary> 
        /// 是否有效
        /// </summary> 
        [Display(Name = "有效")]
        public bool IsOk { get; set; } = true;

        /// <summary>
        /// 是否单页模式
        /// </summary>
        [Display(Name = "单页")]
        public bool IsSinglePage { get; set; }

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
        [Display(Name = "名称"),TreeDataMainText]
		[Required(ErrorMessage = "请输入菜单名称")]

		public string Names { get; set; }

        /// <summary> 
        /// 图标名 
        /// </summary> 
        [Display(Name = "图标"),TreeDataIco]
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
        public string JurDef { get; set; } = "[{\"ID\":1,\"JurName\":\"显示\",\"JurEname\":\"Show\",\"SNO\":1},{\"ID\":2,\"JurName\":\"打开\",\"JurEname\":\"Open\",\"SNO\":2}]";

		/// <summary> 
		/// 注释 
		/// </summary> 
		[Column("b_menu.ExpNote"),Display(Name = "注释")]
		public string ExpNote { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool HasChildren { get; set; }
    }
}
