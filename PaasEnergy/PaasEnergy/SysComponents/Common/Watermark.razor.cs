using Microsoft.JSInterop;

namespace PaasEnergy.SysComponents.Common
{
    public partial class Watermark
    {
        
        [Inject]
        [NotNull]
        private IJSRuntime? JSRuntime { get; set; }

        [NotNull]
        private static IJSObjectReference JsModule { get; set; }

        private static string BackgroundImageUrl { get; set; } //= "url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg' width='150' height='150' viewBox='0 0 250 250'><text x='50%' y='50%' dominant-baseline='middle' text-anchor='middle' font-size='30' fill='rgba(0,0,0,0.2)' transform='rotate(-45 150 150)'>AS-DCIMS</text></svg>\")";

        public static long IDUser { get; set; }

        public static string UserName { get; set; }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            try
            {
                JsModule = await JSRuntime.InvokeAsync<IJSObjectReference>("import", "./SysComponents/Common/Watermark.razor.js");

                // if (firstRender)
                // {
                //     if (IDUser <= 0)
                //     {
                //         BackgroundImageUrl = "url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg' width='150' height='150' viewBox='0 0 250 250'><text x='50%' y='50%' dominant-baseline='middle' text-anchor='middle' font-size='30' fill='rgba(0,0,0,0.2)' transform='rotate(-45 150 150)'>AS-DCIMS</text></svg>\")";
                //
                //         await JsModule.InvokeVoidAsync("setBackgroundImage", "watermark", BackgroundImageUrl);
                //     }
                // }

                await base.OnAfterRenderAsync(firstRender);
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }

        public static async Task GetWatermarkText()
        {
            if (IDUser > 0)
            {
                BackgroundImageUrl = $"url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg' width='150' height='150' viewBox='0 0 300 300'><text x='50%' y='50%' dominant-baseline='middle' text-anchor='middle' font-size='30' fill='rgba(0,0,0,0.2)' transform='rotate(-45 150 150)'>AS-DCIMS {UserName}</text></svg>\")";

                await JsModule.InvokeVoidAsync("setBackgroundImage", "watermark", BackgroundImageUrl);
            }
            else
            {
                BackgroundImageUrl = "";
                
                await JsModule.InvokeVoidAsync("setBackgroundImage", "watermark", BackgroundImageUrl);
            }
        }
    }
}
