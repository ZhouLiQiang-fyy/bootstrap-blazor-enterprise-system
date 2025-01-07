using Microsoft.AspNetCore.Components.Forms;

namespace PaasEnergy.Extensions
{
    /// <summary>
    /// 文件上传帮助类
    /// </summary>
    public static class FileUploadExtension
    {
        /// <summary>
        /// 上传文件
        /// </summary>
        /// <param name="evn"></param>
        /// <param name="appSettings"></param>
        /// <param name="file"></param>
        /// <param name="isCover">是否覆盖文件 true-是；false-否</param>
        /// <param name="type">文件上传到本地还是OSS标识字段 true-本地；false-OSS</param>
        /// <returns></returns>
        public static async Task<(string, string, bool)> UploadFile(IWebHostEnvironment evn, AppSettings appSettings, IBrowserFile file, bool isCover = true, bool type = false)
        {
            if (type)
            {
                return await FileUploadToLocalExtension.UploadFileToLocal(evn, file, isCover);
            }
            else
            {
                return await FileUploadToOSSExtension.UploadFileToOSS(appSettings, file, isCover);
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
        /// <param name="type">文件上传到本地还是OSS标识字段 true-本地；false-OSS</param>
        /// <returns></returns>
        public static async Task<(string, string, bool)> UploadFileStream(IWebHostEnvironment evn, AppSettings appSettings, Stream stream, string oldFileName, bool isCover = false, string folder = "images", string ext = ".png", bool type = false)
        {
            if (type)
            {
                return await FileUploadToLocalExtension.UploadFileStreamToLocal(evn, stream, oldFileName, isCover, folder, ext);
            }
            else
            {
                return await FileUploadToOSSExtension.UploadFileStreamToOSS(appSettings, stream, oldFileName, isCover, ext);
            }
        }

        /// <summary>
        /// 删除单个文件
        /// </summary>
        /// <param name="_env"></param>
        /// <param name="appSettings"></param>
        /// <param name="filePath"></param>
        /// <param name="fileName"></param>
        /// <param name="type"></param>
        public static void DeleteFile(IWebHostEnvironment _env, AppSettings appSettings, string filePath, string fileName, bool type = false)
        {
            if (type)
            {
                FileUploadToLocalExtension.DeleteFile(_env, filePath);
            }
            else
            {
                FileUploadToOSSExtension.DeleteObject(appSettings, fileName);
            }
        }

        /// <summary>
        /// 删除批量文件
        /// </summary>
        /// <param name="_env"></param>
        /// <param name="appSettings"></param>
        /// <param name="filePath"></param>
        /// <param name="fileName"></param>
        public static void DeleteFiles(IWebHostEnvironment _env, AppSettings appSettings, List<string> filePaths, List<string> fileNames, bool type = false)
        {
            if (type)
            {
                FileUploadToLocalExtension.DeleteFiles(_env, filePaths);
            }
            else
            {
                FileUploadToOSSExtension.DeleteObjects(appSettings, fileNames);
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
        public async static Task<Stream> GetFileStream(IWebHostEnvironment _env, AppSettings appSettings, string filePath, string fileName, bool type = false)
        {
            Stream stream = null;

            if (type)
            {
                stream = FileUploadToLocalExtension.GetFileStream(_env, filePath);
            }
            else
            {
                stream = FileUploadToOSSExtension.GetObjectStream(appSettings, fileName);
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
