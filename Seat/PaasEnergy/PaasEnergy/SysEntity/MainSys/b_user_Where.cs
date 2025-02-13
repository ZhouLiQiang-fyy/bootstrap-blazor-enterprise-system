using Microsoft.AspNetCore.Components;

namespace PaasEnergy.SysEntity.MainSys
{
    /// <summary>
    /// 
    /// </summary>
    public class b_user_Where
    {
        /// <summary> 
        /// 姓名 
        /// </summary> 
        [EormParameter("b_user", "Uname")]
        public string Uname { get; set; }

        /// <summary> 
        /// 登录名 
        /// </summary> 
        [EormParameter("b_user", "LoginName")]
        public string LoginName { get; set; }

        /// <summary> 
        /// 删除标记 
        /// </summary> 
        [EormParameter("b_user", "IsDel")]
        public bool? IsDel { get; set; }
    }
}
