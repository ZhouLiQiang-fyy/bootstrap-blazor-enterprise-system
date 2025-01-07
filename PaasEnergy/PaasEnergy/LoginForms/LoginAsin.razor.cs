using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using PaasEnergy.SysComponents.Common;

namespace PaasEnergy.LoginForms
{
    public class LoginAsinBase : LoginCore
    {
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
