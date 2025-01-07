using System.ComponentModel.DataAnnotations;

namespace PaasEnergy.SysEntity.MainSys
{
    /// <summary>
    /// 角色表
    /// </summary>
    [Table("b_role")]
    public class b_role
    {
        /// <summary> 
        ///  
        /// </summary> 
        [Column("b_role.ID")]
        public Int64 ID { get; set; }

        /// <summary> 
        /// 是否有效 
        /// </summary> 
        [Column("b_role.IsOk"), Display(Name = "有效")]
        public bool IsOk { get; set; }

        /// <summary> 
        /// 角色名 
        /// </summary> 
        [Column("b_role.Rname"), Required(ErrorMessage = "请输入角色名"),Display(Name = "角色名")]
        public string Rname { get; set; }

        /// <summary> 
        /// 备注 
        /// </summary> 
        [Column("b_role.Explanatory")]
        public string Explanatory { get; set; }

        /// <summary> 
        /// 是否为平台超级角色 
        /// </summary> 
        [Column("b_role.IsSuper")]
        public bool IsSuper { get; set; }

        /// <summary> 
        /// 系统ID 
        /// </summary> 
        [Column("b_role.ID_Sys"), Required(ErrorMessage = "请输入系统ID"), Display(Name = "系统ID")]
        public Int64? ID_Sys { get; set; }

        /// <summary> 
        /// 企业ID 
        /// </summary> 
        [Column("b_role.ID_Ent"), Required(ErrorMessage = "请输入企业ID"), Display(Name = "企业ID")]
        public Int64? ID_Ent { get; set; }
    }
}
