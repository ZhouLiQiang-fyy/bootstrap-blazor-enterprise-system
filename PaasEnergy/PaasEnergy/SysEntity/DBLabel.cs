using System.ComponentModel;

namespace PaasEnergy.SysEntity
{
	/// <summary>
	/// 数据库标签
	/// </summary>
	public enum DBLabel
	{
		None = 0,
		/// <summary>
		/// 主系统
		/// </summary>
		[Description("主系统")]
		MainSys = 1,
		/// <summary>
		/// 物联网系统
		/// </summary>
		[Description("物联网系统")]
		IoT = 2,
		/// <summary>
		/// OA系统
		/// </summary>
		[Description("OA系统")]
		OA = 3,
        /// <summary>
        /// OA系统
        /// </summary>
        [Description("拆车系统")]
        DismantlingTheCar = 4,
        /// <summary>
        /// 座椅系统
        /// </summary>
        [Description("座椅系统")]
        SeatSys = 5,
    }

    /// <summary>
    /// 基本权限
    /// </summary>
	public enum JurBase
	{
        /// <summary>
        /// 显示
        /// </summary>
		[Description("显示")]
        Show = 1,
        /// <summary>
        /// 打开
        /// </summary>
		[Description("打开")]
        Open = 2,
        /// <summary>
        /// 新增
        /// </summary>
		[Description("新增")]
        Add = 3,
        /// <summary>
        /// 修改
        /// </summary>
		[Description("修改")]
        Update = 4,
        /// <summary>
        /// 删除
        /// </summary>
		[Description("删除")]
        Del = 5,
        /// <summary>
        /// 详情
        /// </summary>
		[Description("详情")]
        Details = 6,
        /// <summary>
        /// 导入
        /// </summary>
		[Description("导入")]
        Import = 7,
        /// <summary>
        /// 导出
        /// </summary>
		[Description("导出")]
        Export = 8,
        /// <summary>
        /// 打印
        /// </summary>
		[Description("打印")]
        Print = 9,
        /// <summary>
        /// 报表
        /// </summary>
		[Description("报表")]
        Report = 10,
        /// <summary>
        /// 审核
        /// </summary>
		[Description("审核")]
        Valset = 11,
        /// <summary>
        /// 退审
        /// </summary>
		[Description("退审")]
        WithdrawValset = 12,
        /// <summary>
        /// 仅操作本人的业务
        /// </summary>
		[Description("仅操作本人的业务")]
        OnlySelf = 13,
        /// <summary>
        /// 可操作他人的业务
        /// </summary>
		[Description("可操作他人的业务")]
        OptOthers = 14,
    }
}
