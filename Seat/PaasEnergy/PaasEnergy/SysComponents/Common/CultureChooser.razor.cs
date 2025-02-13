using EnergyAssembly;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace PaasEnergy.SysComponents.Common;

/// <summary>
/// 
/// </summary>
public partial class CultureChooser
{
    /// <summary>
    /// 数据库管理对象
    /// </summary>
    [Parameter]
    public EormDbMg _EormDbMg { get; set; }

    [CascadingParameter]
    protected StateProvider _StateProvider { get; set; }

    [Inject]
    [NotNull]
    private IOptionsMonitor<BootstrapBlazorOptions>? BootstrapOptions { get; set; }

    //[Inject]
    //[NotNull]
    //private IOptionsMonitor<WebsiteOptions>? WebsiteOption { get; set; }

    [Inject]
    [NotNull]
    private IStringLocalizer<CultureChooser>? Localizer { get; set; }

    [Inject]
    [NotNull]
    private NavigationManager? NavigationManager { get; set; }

    private string? ClassString => CssBuilder.Default("culture-selector")
        .AddClassFromAttributes(AdditionalAttributes)
        .Build();

    private string SelectedCulture { get; set; } = CultureInfo.CurrentUICulture.Name;

    [NotNull]
    private string? Label { get; set; }

    /// <summary>
    /// OnInitialized 方法
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        Label ??= Localizer[nameof(Label)];
    }

    private async Task SetCulture(SelectedItem item)
    {   //不用考虑WASM模式
        if (SelectedCulture != item.Value)
        {
            var culture = item.Value;
            EormLanguageType lanType = EormLanguageType.zh_CN;
            switch (culture)
            {
                case "en-US":
                    lanType = EormLanguageType.en_US;
                    break;
            }
            foreach (var db in _EormDbMg.Get_AllEormClient())
            {
                db._EormClient.LanguageTypeNow = lanType;
            }

            _StateProvider.NowLanguageType = lanType;

            var uri = new Uri(NavigationManager.Uri).GetComponents(UriComponents.PathAndQuery, UriFormat.Unescaped);
            var query = $"?culture={Uri.EscapeDataString(culture)}&redirectUri={Uri.EscapeDataString(uri)}";

            // use a path that matches your culture redirect controller from the previous steps
            NavigationManager.NavigateTo("/Culture/SetCulture" + query, forceLoad: true);
        }

        //if (OperatingSystem.IsBrowser())
        //{
        //    var cultureName = item.Value;
        //    if (cultureName != CultureInfo.CurrentCulture.Name)
        //    {
        //        await JSRuntime.SetCulture(cultureName);
        //        var culture = new CultureInfo(cultureName);
        //        CultureInfo.CurrentCulture = culture;
        //        CultureInfo.CurrentUICulture = culture;

        //        NavigationManager.NavigateTo(NavigationManager.Uri, forceLoad: true);
        //    }
        //}
        //else
        //{
        //    // 使用 api 方式 适用于 Server-Side 模式
        //    if (SelectedCulture != item.Value)
        //    {
        //        var culture = item.Value;
        //        var uri = new Uri(NavigationManager.Uri).GetComponents(UriComponents.PathAndQuery, UriFormat.Unescaped);
        //        var query = $"?culture={Uri.EscapeDataString(culture)}&redirectUri={Uri.EscapeDataString(uri)}";

        //        // use a path that matches your culture redirect controller from the previous steps
        //        NavigationManager.NavigateTo("/Culture/SetCulture" + query, forceLoad: true);
        //    }
        //}
    }

    private static string GetDisplayName(CultureInfo culture)
    {
        string? ret;
        if (OperatingSystem.IsBrowser())
        {
            ret = culture.Name switch
            {
                "zh-CN" => "中文（中国）",
                "en-US" => "English (United States)",
                _ => ""
            };
        }
        else
        {
            ret = culture.NativeName;
        }
        return ret;
    }
}
