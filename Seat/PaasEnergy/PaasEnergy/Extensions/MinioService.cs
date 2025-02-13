using Minio;
using Minio.DataModel;
using Minio.DataModel.Args;
using Minio.DataModel.Response;
using MongoDB.Driver;
using System.Web;

namespace PaasEnergy.Extensions;

/// <summary>
/// Minio操作类
/// </summary>
public class MinioService
{
    private readonly IMinioClient _minioClient;
    private readonly string _bucketName;

    public MinioService(IConfiguration configuration)
    {
        var minioConfig = configuration.GetSection("OSS_Settings");
        var endpoint = minioConfig["EndPoint"];
        var accessKey = minioConfig["AccessKey_ID"];
        var secretKey = minioConfig["Access_Key_Secret"];
        var enableSSL = minioConfig.GetValue<bool>("EnableSSL");

        // 确保读取 bucketName 配置项
        _bucketName = minioConfig["BucketName"] ?? throw new ArgumentNullException("BucketName未设置！");

        // 使用 MinioClient 的构造函数创建客户端
        _minioClient = new MinioClient()
            .WithEndpoint(endpoint)
            .WithCredentials(accessKey, secretKey)
            .WithSSL(enableSSL)
            .Build();
    }
    
    public async Task<bool> BucketExistAsync(string bucketName)
    {
        var beArgs = new BucketExistsArgs()
            .WithBucket(bucketName);
        bool found = await _minioClient.BucketExistsAsync(beArgs);
        return found;
    }

    public async Task MakeBucketAsync(string bucketName)
    {
        var mbArgs = new MakeBucketArgs()
                .WithBucket(bucketName);
        await _minioClient.MakeBucketAsync(mbArgs);

        var policy = $@"{{
    ""Version"": ""2012-10-17"",
    ""Statement"": [
        {{
            ""Effect"": ""Allow"",
            ""Principal"": {{
                ""AWS"": [
                    ""*""
                ]
            }},
            ""Action"": [
                ""s3:GetBucketLocation"",
                ""s3:ListBucket""
            ],
            ""Resource"": [
                ""arn:aws:s3:::{bucketName}""
            ]
        }},
        {{
            ""Effect"": ""Allow"",
            ""Principal"": {{
                ""AWS"": [
                    ""*""
                ]
            }},
            ""Action"": [
                ""s3:GetObject""
            ],
            ""Resource"": [
                ""arn:aws:s3:::{bucketName}/*""
            ]
        }}
    ]
}}";
        var policyArgs = new SetPolicyArgs().WithBucket(bucketName).WithPolicy(policy);
        // 设置桶的访问策略
        await _minioClient.SetPolicyAsync(policyArgs);
    }

    /// <summary>
    /// 文件上传
    /// </summary>
    /// <param name="objectName">文件流的文件名(格式)：folderName/fileName，如果是在根目录下，则直接为fileName即可</param>
    /// <param name="fileStream">文件流</param>
    /// <param name="fileSize">文件大小</param>
    /// <param name="fileName">文件路径，如果直接读取本地文件，则使用这个；此参数不可与文件流的方式共用</param>
    /// <param name="contentType">文件MIME类型</param>
    /// <param name="headers">Http标头</param>
    /// <param name="progress">进度条</param>
    /// <returns>是否上传成功</returns>
    public async Task<bool> UploadFileAsync(string objectName, Stream? fileStream = null, long? fileSize = null, string? fileName = null,
        string? contentType = null, IDictionary<string, string>? headers = null,
        IProgress<ProgressReport>? progress = null)
    {
        if (string.IsNullOrWhiteSpace(fileName) && fileStream is null)
            throw new InvalidOperationException("文件流和文件读取路径不能同时为空！");

        if (!string.IsNullOrWhiteSpace(fileName) && fileStream is not null)
            throw new InvalidOperationException("文件流方式上传和文件读取路径方式上传只能同时存在一个！");

        // Check object size when using stream data
        if (fileStream is not null && fileStream.Length == 0 && fileSize is not > 0)
            throw new InvalidOperationException($"文件大小未设置！");

        // Make a bucket on the server, if not already present.
        bool found = await BucketExistAsync(_bucketName);
        if (!found)
        {
            await MakeBucketAsync(_bucketName);
        }

        // Upload a file to bucket.
        var putObjectArgs = new PutObjectArgs()
            .WithBucket(_bucketName)
            .WithContentType(contentType)
            .WithHeaders(headers)
            .WithObject(objectName)
            .WithProgress(progress);

        if (fileStream != null)
        {
            putObjectArgs.WithStreamData(fileStream).WithObjectSize(fileSize ?? fileStream.Length);
        }
        else if (!string.IsNullOrWhiteSpace(fileName))
        {
            putObjectArgs.WithFileName(fileName);
        }

        PutObjectResponse success = await _minioClient.PutObjectAsync(putObjectArgs);

        return !string.IsNullOrWhiteSpace(success.Etag);
    }

    /// <summary>
    /// 下载文件
    /// </summary>
    /// <param name="objectName"></param>
    /// <returns></returns>
    public async Task<bool> DownloadFileAsync(string objectName, string savePath)
    {
        var args = new GetObjectArgs()
            .WithBucket(_bucketName)
            .WithFile(savePath)
            .WithObject(objectName);

        var res = await _minioClient.GetObjectAsync(args);

        return !(res is null or  { Size: 0});
    }

    /// <summary>
    /// 下载文件流
    /// </summary>
    /// <param name="objectName"></param>
    /// <returns></returns>
    public async Task GetFileStreamAsync(string objectName, Action<Stream> HandleStream)
    {
        var args = new GetObjectArgs()
            .WithBucket(_bucketName)
            .WithObject(objectName)
            .WithCallbackStream(HandleStream);

        await _minioClient.GetObjectAsync(args);
    }

    /// <summary>
    /// 获取文件流并实时更新进度
    /// </summary>
    /// <param name="objectName">对象名称</param>
    /// <param name="progressCallback">进度更新回调</param>
    /// <returns>文件字节数组</returns>
    public async Task<MemoryStream> GetFileStreamWithProgressAsync(string objectName, Action<double> progressCallback)
    {
        // 获取文件元数据
        var statObjectArgs = new StatObjectArgs()
            .WithBucket(_bucketName)
            .WithObject(objectName);
        var objectStat = await _minioClient.StatObjectAsync(statObjectArgs);
        var totalSize = objectStat.Size;

        const int chunkSize = 81920; // 每次下载 80 KB
        long totalRead = 0;
        int chunkCount = (int)Math.Ceiling((double)totalSize / chunkSize);

        using MemoryStream outputStream = new MemoryStream();
        for (int i = 0; i < chunkCount; i++)
        {
            long offset = i * chunkSize;
            long length = Math.Min(chunkSize, totalSize - offset);

            var getObjectArgs = new GetObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(objectName)
                .WithOffsetAndLength(offset, length)
                .WithCallbackStream((stream) =>
                {
                    stream.CopyTo(outputStream);
                });
            await _minioClient.GetObjectAsync(getObjectArgs);
            totalRead += length;
            double progress = (double)totalRead / totalSize * 100;
            progressCallback(progress);
        }

        outputStream.Position = 0;
        return outputStream;
    }

    /// <summary>
    /// 下载文件到本地
    /// </summary>
    /// <param name="bucketName"></param>
    /// <param name="objectName"></param>
    /// <param name="filePath"></param>
    /// <param name="onProgress"></param>
    /// <returns></returns>
    public async Task DownloadFileWithProgressAsync(string bucketName, string objectName, string filePath, Action<double> onProgress)
    {
        long objectSize = 0;

        // 获取对象的元数据，确定大小
        var statObjectArgs = new StatObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectName);
        var objectStat = await _minioClient.StatObjectAsync(statObjectArgs);
        objectSize = objectStat.Size;

        // 下载文件
        var getObjectArgs = new GetObjectArgs()
            .WithBucket(bucketName)
            .WithObject(objectName)
            .WithCallbackStream(async stream =>
            {
                using var fileStream = File.Create(filePath);
                var buffer = new byte[81920]; // 80 KB
                long totalRead = 0;
                int bytesRead;

                while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    await fileStream.WriteAsync(buffer, 0, bytesRead);
                    totalRead += bytesRead;

                    // 计算并更新进度
                    double progress = (double)totalRead / objectSize * 100;
                    onProgress(progress);
                }
            });

        await _minioClient.GetObjectAsync(getObjectArgs);
    }

    /// <summary>
    /// 删除单个文件
    /// </summary>
    /// <param name="objectName"></param>
    /// <returns></returns>
    public async Task RemoveFileAsync(string objectName)
    {
        var args = new RemoveObjectArgs()
            .WithBucket(_bucketName)
            .WithObject(objectName);

        // 删除对象
        await _minioClient.RemoveObjectAsync(args);
    }

    /// <summary>
    /// 批量删除文件
    /// </summary>
    /// <param name="objectNames"></param>
    /// <returns></returns>
    public async Task RemoveFilesAsync(List<string> objectNames)
    {
        var args = new RemoveObjectsArgs()
            .WithBucket(_bucketName)
            .WithObjects(objectNames);

        await _minioClient.RemoveObjectsAsync(args);
    }

    /// <summary>
    /// 获取Bucket下的所有Object对象
    /// </summary>
    /// <param name="isRecursive">是否递归</param>
    /// <returns></returns>
    public Task<List<MinioItem>> ListObjectsArgs(string prefix, bool isRecursive = false)
    {
        var args = new ListObjectsArgs()
            .WithBucket(_bucketName)
            .WithPrefix(prefix)
            .WithRecursive(isRecursive);

        var enums = _minioClient.ListObjectsEnumAsync(args).ToBlockingEnumerable();

        var res = enums.OrderByDescending(d => d.IsDir).Select(d =>
        {
            //解决中文乱码问题
            var decodedKey = HttpUtility.UrlDecode(d.Key);

            return new MinioItem()
            {
                Key = decodedKey,
                KeyF = "%2F" + decodedKey,
                Name = decodedKey.Replace(prefix, "").TrimEnd('/'),
                IsDir = d.IsDir,
                Size = d.IsDir ? null : ConvertSize(d.Size),
                LastModifiedDateTime = d.LastModifiedDateTime,
            };
        }).ToList();

        return Task.FromResult(res);
    }

    /// <summary>
    /// 单位转化
    /// </summary>
    /// <param name="size"></param>
    /// <returns></returns>
    private string ConvertSize(ulong size)
    {
        var temp = Math.Round(size / 1024.0, 1);

        if (temp < 1024)
        {
            return temp + "KB";
        }
        else
        {
            temp = Math.Round(temp / 1024, 1);
            if (temp < 1024)
            {
                return temp + "MB";
            }
            else
            {
                temp = Math.Round(temp / 1024, 1);
                if (temp < 1024)
                {
                    return temp + "GB";
                }
                else
                {
                    temp = Math.Round(temp / 1024, 1);
                    return temp + "TB";
                }
            }
        }
    }

    /// <summary>
    /// 复制替换原文件的元数据
    /// </summary>
    /// <returns></returns>
    public async Task CopyToReplaceFile(string objectName, string contentType = "application/octet-stream")
    {
        var sourceArgs = new CopySourceObjectArgs()
            .WithBucket(_bucketName)
            .WithObject(objectName);

        var args = new CopyObjectArgs()
            .WithBucket(_bucketName)
            .WithCopyObjectSource(sourceArgs)
            .WithObject(objectName)
            .WithContentType(contentType)
            .WithReplaceMetadataDirective(true);

        await _minioClient.CopyObjectAsync(args);
    }

    /// <summary>
    /// 获取文件的ContentType类型
    /// </summary>
    /// <param name="objectName"></param>
    /// <returns></returns>
    public async Task<string> GetContentType(string objectName)
    {
        var stat = new StatObjectArgs()
            .WithBucket(_bucketName)
            .WithObject(objectName);

        var statObj = await _minioClient.StatObjectAsync(stat);

        return statObj == null ? throw new Exception($"【{Path.GetFileName(objectName)}】文件不存在！") : statObj.ContentType;
    }

    /// <summary>
    /// 比较ContentType
    /// </summary>
    /// <param name="objectName"></param>
    /// <param name="contentType"></param>
    /// <returns></returns>
    public async Task<bool> CompareContentType(string objectName, string contentType = "application/octet-stream")
    {
        string ct = await GetContentType(objectName);

        if (ct.Equals(contentType))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// 获取文件的ContentType类型
    /// </summary>
    /// <param name="objectName"></param>
    /// <returns></returns>
    public async Task<bool> ObjectExists(string objectName)
    {
        try
        {
            var stat = new StatObjectArgs()
                .WithBucket(_bucketName)
                .WithObject(objectName);

            var statObj = await _minioClient.StatObjectAsync(stat);
            return !(statObj == null || statObj.Size <= 0);
        }
        catch (Exception)
        {
            return false;
        }

    }
}

public class MinioItem
{
    /// <summary>
    /// ObjectName
    /// </summary>
    public string Key { get; set; }

    /// <summary>
    /// %2F拼接Key
    /// </summary>
    public string KeyF { get; set; }

    /// <summary>
    /// 剔除Prefix前缀后的内容
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 是否文件夹
    /// </summary>
    public bool IsDir { get; set; }

    /// <summary>
    /// 转换后的文件大小
    /// </summary>
    public string? Size { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime? LastModifiedDateTime { get; set; }

    /// <summary>
    /// 文件或文件夹类型
    /// </summary>
    public string Type { get { return IsDir ? "文件夹" : (Path.GetExtension(Name) + "文件"); } }

    /// <summary>
    /// 是否隐藏文件夹双击进入转圈圈
    /// </summary>
    public bool HideLoading { get; set; } = true;

    /// <summary>
    /// 是否隐藏文件下载转圈圈
    /// </summary>
    public bool HideDownloadLoading { get; set; } = true;

    /// <summary>
    /// 是否勾选
    /// </summary>
    public bool IsCheck { get; set; } = false;
}