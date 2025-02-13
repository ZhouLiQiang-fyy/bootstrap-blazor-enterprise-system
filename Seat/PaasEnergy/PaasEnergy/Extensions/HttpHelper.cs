using Newtonsoft.Json;
using System.Text;

namespace PaasEnergy.Extensions
{
    public static class HttpHelper
    {
        /// <summary>
        /// 接口调用
        /// </summary>
        /// <param name="url"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string PostData(string url, string data)
        {
            string strResult = string.Empty;
            try
            {
                var httpContent = new StringContent(data, Encoding.UTF8, "application/json");

                HttpClient httpClient = new HttpClient();
                HttpResponseMessage response = httpClient.PostAsync(url, httpContent).Result;

                if (response.IsSuccessStatusCode)
                {
                    strResult = response.Content.ReadAsStringAsync().Result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return strResult;
        }
    }
}
