using Microsoft.AspNetCore.Components.Forms;

namespace PaasEnergy.Extensions
{
    /// <summary>
    /// 文件上传到本地帮助类
    /// </summary>
    public static class FileUploadToLocalExtension
    {
        /// <summary>
        /// 上传文件到本地
        /// </summary>
        /// <param name="_evn">Web主机环境</param>
        /// <param name="file">文件对象</param>
        /// <param name="folder">本地文件夹</param>
        /// <param name="isCover">是否覆盖：true-是；false-否</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static async Task<(string, string, bool)> UploadFileToLocal(IWebHostEnvironment _env, IBrowserFile file, bool isCover = true, string folder = "images", string ext = ".jpg")
        {
            if (file == null)
            {
                throw new ArgumentNullException("上传的文件为空！");
            }

            string fileName = (!string.IsNullOrWhiteSpace(Path.GetExtension(file.Name)) ? file.Name.Replace(Path.GetExtension(file.Name), "") : file.Name) + ext;
            bool exist = DoseFileExist(_env, Path.Combine(folder, fileName));
            if (isCover == false)
            {
                fileName = $"{Guid.NewGuid().ToString("N")}{ext}";
            }

            var filePath = Path.Combine(_env.WebRootPath, folder, fileName);

            var directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (var stream = file.OpenReadStream())
            {
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await stream.CopyToAsync(fileStream);
                }
            }

            return (folder + "/" + fileName, fileName, exist);
        }

        /// <summary>
        /// 上传文件流到本地
        /// </summary>
        /// <param name="_evn">Web主机环境</param>
        /// <param name="stream">文件流</param>
        /// <param name="folder">本地文件夹</param>
        /// <param name="isCover">是否覆盖：true-是；false-否</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static async Task<(string, string, bool)> UploadFileStreamToLocal(IWebHostEnvironment _env, Stream stream, string oldFileName, bool isCover = true, string folder = "images", string ext = ".jpg")
        {
            if (stream == null)
            {
                throw new ArgumentNullException("上传的文件流为空！");
            }
            if (string.IsNullOrWhiteSpace(oldFileName))
            {
                throw new ArgumentNullException("上传的旧文件名为空！");
            }

            string fileName = (!string.IsNullOrWhiteSpace(Path.GetExtension(oldFileName)) ? oldFileName.Replace(Path.GetExtension(oldFileName), "") : oldFileName) + ext;
            bool exist = DoseFileExist(_env, Path.Combine(folder, fileName));
            if (isCover == false)
            {
                fileName = $"{Guid.NewGuid().ToString("N")}{ext}";
            }

            var filePath = Path.Combine(_env.WebRootPath, folder, fileName);

            var directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await stream.CopyToAsync(fileStream);
            }

            return (folder + "/" +fileName, fileName, exist);
        }

        /// <summary>
        /// 判断文件是否存在
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static bool DoseFileExist(IWebHostEnvironment _env, string filePath)
        {
            return File.Exists(Path.Combine(_env.WebRootPath, filePath));
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="filePath"></param>
        public static void DeleteFile(IWebHostEnvironment _env, string filePath)
        {
            File.Delete(Path.Combine(_env.WebRootPath, filePath));
        }

        /// <summary>
        /// 批量删除文件
        /// </summary>
        /// <param name="_env"></param>
        /// <param name="filePath"></param>
        public static void DeleteFiles(IWebHostEnvironment _env, List<string> filePath)
        {
            foreach (string fp in filePath)
            {
                DeleteFile(_env, fp);
            }
        }

        /// <summary>
        /// 下载图片流
        /// </summary>
        /// <param name="_env"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static Stream GetFileStream(IWebHostEnvironment _env, string filePath)
        {
            string path = Path.Combine(_env.WebRootPath, filePath);

            return File.OpenRead(path);
        }
    }
}
