namespace PaasEnergy.SysEntity.MainSys
{
    public class b_enterprise_Where
    {
        /// <summary> 
        /// 企业名称 
        /// </summary> 
        [EormParameter("b_enterprise", "EnterpriseName")]
        public string EnterpriseName { get; set; }
    }
}
