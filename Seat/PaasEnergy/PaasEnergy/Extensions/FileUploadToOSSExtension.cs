using Aliyun.OSS;
using EnergyAssembly.DB.Aliyun.OSS;
using EnergyAssembly.Entity;
using Microsoft.AspNetCore.Components.Forms;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using static System.Net.Mime.MediaTypeNames;

namespace PaasEnergy.Extensions
{
    /// <summary>
    /// 文件上传到OSS服务器帮助类
    /// </summary>
    public static class FileUploadToOSSExtension
    {
        private static OSS_Set oss_settings { get; set; } = null;

        private static OssClient client { get; set; } = null;

        /// <summary>
        /// 获取OSS客户端对象
        /// </summary>
        /// <param name="_appSettings"></param>
        /// <returns></returns>
        private static void GetOssClient(AppSettings _appSettings)
        {
            if (oss_settings == null)
            {
                oss_settings = _appSettings.OSS_Settings;
            }

            if (client == null)
            {
                client = new OssClient(oss_settings.EndPoint, oss_settings.AccessKey_ID, oss_settings.Access_Key_Secret);
            }
        }

        /// <summary>
        /// 上传文件到OSS服务器
        /// </summary>
        /// <param name="_appSettings">配置</param>
        /// <param name="file">文件对象</param>
        /// <param name="isCover">是否覆盖：true-是；false-否</param>
        /// <param name="ext">图片名后缀</param>
        public static async Task<(string, string, bool)> UploadFileToOSS(AppSettings _appSettings, IBrowserFile file, bool isCover = true, string ext = ".jpg")
        {
            if (file == null)
            {
                throw new ArgumentNullException("上传的文件为空！");
            }

            GetOssClient(_appSettings);

            string objectName = Path.Combine(oss_settings.DirName, (!string.IsNullOrWhiteSpace(Path.GetExtension(file.Name)) ? file.Name.Replace(Path.GetExtension(file.Name), "") : file.Name) + ext);
            bool exist = DoesObjectExist(_appSettings, objectName);
            if (isCover == false)
            {
                objectName = Path.Combine(oss_settings.DirName, Guid.NewGuid().ToString("N") + ext);
            }

            using (var fs = file.OpenReadStream(file.Size))
            {
                using (var ms = new MemoryStream())
                {
                    await fs.CopyToAsync(ms);
                    ms.Position = 0;

                    client.PutObject(oss_settings.BucketName, objectName, ms);
                }
            }

            //string path = Path.Combine(oss_settings.BucketUrl, objectName);

            return (objectName, objectName, exist);
        }

        /// <summary>
        /// 上传文件流到OSS服务器
        /// </summary>
        /// <param name="_appSettings">配置</param>
        /// <param name="stream">文件流</param>
        /// <param name="fileName">旧文件名</param>
        /// <param name="isCover">是否覆盖：true-是；false-否</param>
        public static async Task<(string, string, bool)> UploadFileStreamToOSS(AppSettings _appSettings, Stream stream, string oldFileName, bool isCover = true, string ext = ".jpg")
        {
            if (stream == null)
            {
                throw new ArgumentNullException("上传的文件流为空！");
            }
            if (string.IsNullOrWhiteSpace(oldFileName))
            {
                throw new ArgumentNullException("上传的旧文件名为空！");
            }
            GetOssClient(_appSettings);

            string objectName = Path.Combine(oss_settings.DirName, (!string.IsNullOrWhiteSpace(Path.GetExtension(oldFileName)) ? oldFileName.Replace(Path.GetExtension(oldFileName), "") : oldFileName) + ext);
            bool exist = DoesObjectExist(_appSettings, objectName);
            if (isCover == false)
            {
                objectName = Path.Combine(oss_settings.DirName, Guid.NewGuid().ToString("N") + ext);
            }

            using (var ms = new MemoryStream())
            {
                await stream.CopyToAsync(ms);
                ms.Position = 0;

                client.PutObject(oss_settings.BucketName, objectName, ms);
            }

            //string path = Path.Combine(oss_settings.BucketUrl, objectName);

            return (objectName, objectName, exist);
        }

        /// <summary>
        /// 判断OSS中文件是否存在
        /// </summary>
        /// <param name="client"></param>
        /// <param name="objectName"></param>
        /// <returns></returns>
        public static bool DoesObjectExist(AppSettings _appSettings, string objectName)
        {
            if (string.IsNullOrEmpty(objectName))
            {
                return true;
                //throw new ArgumentNullException("传入的文件路径为空！");
            }

            GetOssClient(_appSettings);

            return client.DoesObjectExist(oss_settings.BucketName, objectName);
        }

        /// <summary>
        /// 删除OSS中的单个文件
        /// </summary>
        /// <param name="client"></param>
        /// <param name="objectName"></param>
        /// <returns></returns>
        public static bool DeleteObject(AppSettings _appSettings, string objectName)
        {
            if (string.IsNullOrEmpty(objectName))
            {
                return true;
                //throw new ArgumentNullException("传入的文件路径为空！");
            }

            GetOssClient(_appSettings);

            var res = client.DeleteObject(oss_settings.BucketName, objectName);

            return (res.HttpStatusCode == System.Net.HttpStatusCode.NoContent || res.HttpStatusCode == System.Net.HttpStatusCode.OK);
        }

        /// <summary>
        /// 批量删除OSS中的多个文件
        /// </summary>
        /// <param name="_appSettings"></param>
        /// <param name="objectNames"></param>
        /// <returns></returns>
        public static bool DeleteObjects(AppSettings _appSettings, List<string> objectNames)
        {
            if (objectNames == null || objectNames.Count() <= 0)
            {
                return true;
            }

            GetOssClient(_appSettings);

            // 设置为详细模式，返回所有删除的文件列表。
            var quietMode = false;
            var request = new DeleteObjectsRequest(oss_settings.BucketName, objectNames, quietMode);
            // 删除多个文件。
            var result = client.DeleteObjects(request);

            return (result.HttpStatusCode == System.Net.HttpStatusCode.NoContent || result.HttpStatusCode == System.Net.HttpStatusCode.OK);
        }

        /// <summary>
        /// 下载图片流
        /// </summary>
        /// <param name="_appSettings"></param>
        /// <param name="objectName"></param>
        /// <returns></returns>
        public static Stream GetObjectStream(AppSettings _appSettings, string objectName)
        {
            if (string.IsNullOrWhiteSpace(objectName))
            {
                return null;
            }

            GetOssClient(_appSettings);

            var obj = client.GetObject(oss_settings.BucketName, objectName);

            return obj.Content;
        }
    }
}
