using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Unicode;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// 增加中文编码支持用于定位服务
//Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
//// 增加中文编码支持网页源码显示汉字
//builder.Services.AddSingleton(HtmlEncoder.Create(UnicodeRanges.All));
// 跨域
//builder.Services.AddCors();
// 注入控制器
builder.Services.AddControllers();
// 注入本地化
builder.Services.AddLocalization();

#region 多语言方式1
builder.Services.AddBootstrapBlazor(localizationConfigure: options =>
{
    // 忽略文化信息丢失日志
    options.IgnoreLocalizerMissing = true;

    // 设置 RESX 格式多语言资源文件 如 Program.{CultureName}.resx
    options.ResourceManagerStringLocalizerType = typeof(Program);

    // 设置 Json 格式嵌入式资源文件
    options.AdditionalJsonAssemblies = new[] { typeof(PaasEnergy.App).Assembly };

    var basePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? throw new Exception("Get the assembly root directory exception!");
    var zhPath = Path.Combine(basePath, @"Locales\zh-CN.json");
    var enPath = Path.Combine(basePath, @"Locales\en-US.json");

    // 设置 Json 物理路径文件
    options.AdditionalJsonFiles = new string[]
    {
            zhPath,
            enPath
    };
});
#endregion 多语言方式1

#region 多语言方式2
//builder.Services.AddBootstrapBlazor();
//builder.Services.ConfigureJsonLocalizationOptions(options =>
//{
//    // 忽略本地化键值文化信息丢失
//    options.IgnoreLocalizerMissing = true;

//    // 附加自己的 json 多语言文化资源文件 如 zh-TW.json
//    options.AdditionalJsonAssemblies = new Assembly[]
//    {
//            typeof(PaasEnergy.App).Assembly,
//    };

//    var basePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? throw new Exception("Get the assembly root directory exception!");
//    var zhPath = Path.Combine(basePath, @"Locales\zh-CN.json");
//    var enPath = Path.Combine(basePath, @"Locales\en-US.json");
//    // 设置 Json 物理路径文件
//    options.AdditionalJsonFiles = new string[]
//    {
//            zhPath,
//            enPath
//    };
//});
#endregion 多语言方式2

// 增加多语言支持配置信息
builder.Services.AddRequestLocalization<IOptionsMonitor<BootstrapBlazorOptions>>((localizerOption, blazorOption) =>
{
    blazorOption.OnChange(op => Invoke(op));
    Invoke(blazorOption.CurrentValue);

    void Invoke(BootstrapBlazorOptions option)
    {
        var supportedCultures = option.GetSupportedCultures();
        localizerOption.SupportedCultures = supportedCultures;
        localizerOption.SupportedUICultures = supportedCultures;
    }
});

//注册数据库
EormDbMg _EormDbMg=new EormDbMg();
builder.Services.AddEorm(ref _EormDbMg,builder.Environment.EnvironmentName);

//打印语句
foreach (var item in _EormDbMg.Get_AllEormClient())
{
    item._EormClient.SqlInfoExecEvent += (string sql, string pars) =>
    {
        var printData = "\r\n" +
                                "*********************************SQL Script Start*******************************" +
                                "\r\n" + sql + "\r\n" + "params：" + "\r\n" +
                                 pars +
                                "*********************************SQL Script End*********************************";
        EormFun.WriteLine(printData);
    };
}

//添加EnergyAssembly
builder.Services.AddEnergyAssembly(builder.Environment.EnvironmentName);

// 注入MinIO 服务
builder.Services.AddSingleton<MinioService>();
builder.Services.AddECharts();

var app = builder.Build();

// 启用本地化
var option = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
if (option != null)
{
    app.UseRequestLocalization(option.Value);
}

// 启用转发中间件
//app.UseForwardedHeaders(new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.All });

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

// 多语言切换必要内容
app.MapDefaultControllerRoute();

app.Run();
