namespace PaasEnergy.SysEntity.MainSys
{
    /// <summary>
    /// 枚举权限
    /// </summary>
    [Table("b_jure_num")]
    public class Me_jure_num
    {
        /// <summary> 
        ///  
        /// </summary> 
        [Column("b_jure_num.ID")]
        public int ID { get; set; }

        /// <summary> 
        /// 权限名 
        /// </summary> 
        [Column("b_jure_num.JurName")]
        public string JurName { get; set; }

        /// <summary> 
        /// 权限英文名 
        /// </summary> 
        [Column("b_jure_num.JurEname")]
        public string JurEname { get; set; }

        /// <summary> 
        /// 序号 
        /// </summary> 
        [Column("b_jure_num.SNO"),EormOrderBy]
        public int SNO { get; set; }
    }
}
