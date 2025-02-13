using BootstrapBlazor.Components;
using EnergyAssembly;
using EnergyAssembly.DB.DbMongodb;
using EnergyAssembly.DB.DbRedis;
using EnergyAssembly.Entity;
using EnergyAssembly.Fun;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PaasEnergy.SysComponents.Common;
using System.Diagnostics.CodeAnalysis;

namespace PaasEnergy.Shared
{
    public sealed partial class MainLayout
    {
        [CascadingParameter]
        protected StateProvider _StateProvider { get; set; }

        [Inject]
        protected IServiceProvider _serviceProvider { get; set; }

        [CascadingParameter]
        protected BootstrapBlazorRoot _BootstrapBlazorRoot { get; set; }

        [NotNull]
        [Inject] protected AppSettings _AppSettings { get; set; }

        /// <summary>
        /// 导航对象
        /// </summary>
        [Inject] protected NavigationManager _Navigation { get; set; }

        /// <summary>
        /// Redis数据库操作对象
        /// </summary>
        [Inject] protected RedisDB _RedisDB { get; set; }

        /// <summary>
        /// Mongodb数据库管理对象
        /// </summary>
        [Inject] private MongodbMg _MongodbMg { get; set; }

        /// <summary>
        /// 数据库管理对象
        /// </summary>
        [Inject] protected EormDbMg _EormDbMg { get; set; }

        /// <summary>
        /// OnInitialized 方法
        /// </summary>
        protected override void OnInitialized()
        {
            base.OnInitialized();

            _StateProvider.IsMongodb = _AppSettings.IsMongodb;
            _StateProvider.ImageUrl = _AppSettings.ImageUrl;
            _StateProvider.IsLanEdit = _AppSettings.IsLanEdit;
            MyFun.IsMongodb = _AppSettings.IsMongodb;
            Watermark.IDUser = _StateProvider._LoginInfo.ID_User;
            Watermark.UserName = _StateProvider._LoginInfo.UserName;
            Watermark.GetWatermarkText();
            LoadTheme();
        }

        private async Task<bool> OnAuthorizing(string url)
        {
            string BaseUrl = _Navigation.BaseUri;
            if (BaseUrl == url)
            {
                return true;
            }

            bool ret = true;
            var relativeUrl = _Navigation.ToBaseRelativePath(url);
            if (relativeUrl.StartsWith(@"LoginForms/", StringComparison.OrdinalIgnoreCase))
            {
                ret = true;
            }
            else
            {
                if (null == _StateProvider._NowPageInfo)
                {
                    ret = _StateProvider.AuthorizingNavigation(relativeUrl);
                }
                else
                {
                    if (_StateProvider._NowPageInfo.IsAuthorizingUrl)
                    {
                        ret = _StateProvider.AuthorizingNavigation(relativeUrl);
                    }
                }
            }
            return ret;
        }

        protected Task OnClickMenu(MenuItem item)
        {
            _StateProvider._NowPageInfo = new NowPageInfo()
            {
                CurrentUrl = item.Url,
                Title = item.Text,
                IconName = item.Icon,
                ID_Menu = Convert.ToInt64(item.Id),
            };

            WriteLog(LogTypes.Operation, OperationTypes.Open, $"进入模块：{item.Text}", item.Url);

            if (null == _StateProvider._LoginInfo || null == _StateProvider._LoginInfo.MenuList || _StateProvider._LoginInfo.MenuList.Count == 0)
            {
                return Task.CompletedTask;
            }

            EormMenuInfo menuInfo = _StateProvider._LoginInfo.MenuList.Find(x => x.ID == _StateProvider._NowPageInfo.ID_Menu);
            if (null != menuInfo)
            {
                _StateProvider._NowPageInfo.IsSinglePage = menuInfo.IsSinglePage;
                _StateProvider._NowPageInfo.JurValue = EormFun.FromJSON<List<Eormjure_num>>(menuInfo.JurValue);
            }

            return Task.CompletedTask;
        }

        #region 初始化主题
        private void LoadTheme()
        {
            _StateProvider.Themes.SysTitle = "Seat";

            #region 登录界面
            _StateProvider.Themes.LoginForm.PageTitle = "Seat";
            _StateProvider.Themes.LoginForm.BackgroundImageUrl = "bg5.jpg";
            #endregion 登录界面
        }
        #endregion 初始化主题

        protected void Logout()
        {
            WriteLog(LogTypes.Operation, OperationTypes.Logout, $"注销账户");
            LoginGO loginGO = new LoginGO();
            loginGO.Logout(_RedisDB, _AppSettings, _StateProvider, _Navigation);
        }

        /// <summary>
        /// 写入操作日志
        /// </summary>
        /// <param name="_LogType">日志类型</param>
        /// <param name="_OperationType">操作动作类型</param>
        /// <param name="_OperationContent">操作内容</param>
        /// <param name="_ScriptContent">脚本</param>
        private void WriteLog(LogTypes _LogType, OperationTypes _OperationType, string _OperationContent, string _ScriptContent = "")
        {
            Operation_Log_Dat oldat = new Operation_Log_Dat(_LogType, _StateProvider._LoginInfo.EntName, _StateProvider._LoginInfo.SysName,
          _StateProvider._LoginInfo.ID_User.ToString(), _StateProvider._LoginInfo.UserName, _StateProvider._NowPageInfo.Title,
          _OperationType, _OperationContent, _ScriptContent);
            MyFun.WriteLogDat(_MongodbMg, oldat);
        }

        protected async void OnChangedEntSys()
        {
            await InvokeAsync(StateHasChanged);
        }
    }
}
