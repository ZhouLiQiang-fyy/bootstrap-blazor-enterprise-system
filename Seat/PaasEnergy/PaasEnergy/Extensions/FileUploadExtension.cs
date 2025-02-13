using Microsoft.AspNetCore.Components.Forms;

namespace PaasEnergy.Extensions
{
    /// <summary>
    /// 文件上传帮助类
    /// </summary>
    public static class FileUploadExtension
    {
        //文件上传到本地还是OSS标识字段 true-OSS，false-本地
        public static bool type = ConfigurationExtension.Get<bool>("IsOss");

        /// <summary>
        /// 上传文件
        /// </summary>
        /// <param name="evn"></param>
        /// <param name="appSettings"></param>
        /// <param name="file"></param>
        /// <param name="isCover">是否覆盖文件 true-是；false-否</param>
        /// <returns></returns>
        public static async Task<(string, string, bool)> UploadFile(IWebHostEnvironment evn, AppSettings appSettings, IBrowserFile file, bool isCover = true, string folder = "images", string ext = ".jpg")
        {
            if (type)
            {
                return await FileUploadToOSSExtension.UploadFileToOSS(appSettings, file, isCover, ext);
            }
            else
            {
                return await FileUploadToLocalExtension.UploadFileToLocal(evn, file, isCover, folder, ext);
            }
        }

        /// <summary>
        /// 上传文件流
        /// </summary>
        /// <param name="evn"></param>
        /// <param name="appSettings"></param>
        /// <param name="stream"></param>
        /// <param name="oldFileName"></param>
        /// <param name="isCover">是否覆盖文件 true-是；false-否</param>
        /// <param name="folder">wwwroot里的文件夹</param>
        /// <param name="ext">文件后缀</param>
        /// <returns></returns>
        public static async Task<(string, string, bool)> UploadFileStream(IWebHostEnvironment evn, AppSettings appSettings, Stream stream, string oldFileName, bool isCover = false, string folder = "images", string ext = ".png")
        {
            if (type)
            {
                return await FileUploadToOSSExtension.UploadFileStreamToOSS(appSettings, stream, oldFileName, isCover, ext);
            }
            else
            {
                return await FileUploadToLocalExtension.UploadFileStreamToLocal(evn, stream, oldFileName, isCover, folder, ext);
            }
        }

        /// <summary>
        /// 删除单个文件
        /// </summary>
        /// <param name="_env"></param>
        /// <param name="appSettings"></param>
        /// <param name="filePath"></param>
        /// <param name="fileName"></param>
        public static void DeleteFile(IWebHostEnvironment _env, AppSettings appSettings, string filePath, string fileName)
        {
            if (type)
            {
                FileUploadToOSSExtension.DeleteObject(appSettings, fileName);
            }
            else
            {
                FileUploadToLocalExtension.DeleteFile(_env, filePath);
            }
        }

        /// <summary>
        /// 删除批量文件
        /// </summary>
        /// <param name="_env"></param>
        /// <param name="appSettings"></param>
        /// <param name="filePaths"></param>
        /// <param name="fileNames"></param>
        public static void DeleteFiles(IWebHostEnvironment _env, AppSettings appSettings, List<string> filePaths, List<string> fileNames)
        {
            if (type)
            {
                FileUploadToOSSExtension.DeleteObjects(appSettings, fileNames);
            }
            else
            {
                FileUploadToLocalExtension.DeleteFiles(_env, filePaths);
            }
        }

        /// <summary>
        /// 下载图片流
        /// </summary>
        /// <param name="_env"></param>
        /// <param name="appSettings"></param>
        /// <param name="filePath"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public async static Task<Stream> GetFileStream(IWebHostEnvironment _env, AppSettings appSettings, string filePath, string fileName)
        {
            Stream stream = null;

            if (type)
            {
                stream = FileUploadToOSSExtension.GetObjectStream(appSettings, fileName);
            }
            else
            {
                stream = FileUploadToLocalExtension.GetFileStream(_env, filePath);
            }

            MemoryStream memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            stream.Close();
            stream.Dispose();

            return memoryStream;
        }

        /// <summary>
        /// 获取文件名
        /// </summary>
        /// <param name="appSettings"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static string GetFileName(AppSettings appSettings, string filePath)
        {
            if (filePath.Contains(appSettings.OSS_Settings.EndPoint))
            {
                //OSS的
                return appSettings.OSS_Settings.DirName + Path.GetFileName(filePath);
            }
            else
            {
                return Path.GetFileName(filePath);
            }
        }
    }
}
