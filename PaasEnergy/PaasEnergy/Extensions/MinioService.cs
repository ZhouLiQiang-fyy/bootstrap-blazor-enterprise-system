using Minio;
using Minio.DataModel;
using Minio.DataModel.Args;
using Minio.DataModel.Response;
using Minio.Helper;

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

}
