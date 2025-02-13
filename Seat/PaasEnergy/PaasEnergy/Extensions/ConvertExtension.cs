using System;

namespace PaasEnergy.Extensions
{
    public static class ConvertExtension
    {
        /// <summary>
        /// 将时间差转为天时分
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public static string GetDhmOfTimeSpan(DateTime? endTime)
        {
            DateTime startTime = DateTime.Now;
            if (endTime == null || endTime <= startTime)
            {
                return "已截止";
            }

            // 计算时间差
            TimeSpan timeDifference = endTime.Value - startTime;

            // 提取天数、小时数和分钟数
            int days = timeDifference.Days;
            int hours = timeDifference.Hours;
            int minutes = timeDifference.Minutes;

            return $"{days}天{hours}时{minutes}分";
        }
    }
}
