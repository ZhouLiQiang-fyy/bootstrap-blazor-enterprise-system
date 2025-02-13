using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using PaasEnergy.SysComponents.Common;

namespace PaasEnergy.LoginForms
{
    public class LoginAsinBase : LoginCore
    {
        protected Dictionary<int, string> videoS = new Dictionary<int, string>() {
        { 1,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/3.mp4"},
        { 2,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/1.mp4"},
        { 3,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/2.mp4"},
        { 4,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/4.mp4"},
        { 5,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/5.mp4"},
        { 6,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/6.mp4"},
        { 7,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/7.mp4"},
        { 8,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/8.mp4"},
        { 9,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/9.mp4"},
        { 10,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/10.mp4"},
        { 11,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/11.mp4"},
        { 12,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/12.mp4"},
        { 13,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/13.mp4"},
        { 14,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/14.mp4"},
        { 15,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/15.mp4"},
        { 16,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/16.mp4"},
        { 17,"https://paas-energy.oss-cn-heyuan.aliyuncs.com/17.mp4"}
    };

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                try
                {
                    Watermark.IDUser = 0;
                    Watermark.UserName = "";
                    await Watermark.GetWatermarkText();
                }
                catch (Exception ex)
                {
                    _MsgBox.Show(ex.Message, AlertTypes.Error);
                }
            }
        }

        protected async Task OnClickLogin(EditContext context)
        {
            try
            {
                await UserLogin();

                Watermark.IDUser = _StateProvider._LoginInfo.ID_User;
                Watermark.UserName = _StateProvider._LoginInfo.UserName;
                await Watermark.GetWatermarkText();
            }
            catch (Exception ex)
            {
                _MsgBox.Show(ex.Message, AlertTypes.Error);
            }
        }
    }
}
