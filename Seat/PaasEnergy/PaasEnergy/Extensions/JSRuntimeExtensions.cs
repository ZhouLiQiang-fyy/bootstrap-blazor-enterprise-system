using Microsoft.JSInterop;

namespace PaasEnergy.Extensions;

/// <summary>
/// 
/// </summary>
public static class JSRuntimeExtensions
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="jsRuntime"></param>
    /// <param name="cultureName"></param>
    public static ValueTask SetCulture(this IJSRuntime jsRuntime, string cultureName) => jsRuntime.InvokeVoidAsync("BB.blazorCulture.set", cultureName);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="jsRuntime"></param>
    public static ValueTask<string> GetCulture(this IJSRuntime jsRuntime) => jsRuntime.InvokeAsync<string>("BB.blazorCulture.get");
}
