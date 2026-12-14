using AFAS.Authorization.Attributes;
using AFAS.Business.Account;
using AFAS.Models.Account;
using Microsoft.AspNetCore.Mvc;
using Mr1Ceng.Util;
using System.Reflection;
using WingWell.WebApi.Platform;

namespace AFAS.Controllers
{
    [ApiController]
    [ApiExplorerSettings(GroupName = WebApiConfig.Account)]
    [Route("[controller]/[action]")]
    public class AccountController : ControllerBase
    {
        private readonly IUserLoginService loginService;
        private readonly IUserLogoutService logoutService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IUserLoginService userLoginService, IUserLogoutService userLogoutService, ILogger<AccountController> logger)
        {
            _logger = logger;
            loginService = userLoginService;
            logoutService = userLogoutService;
        }

        /// <summary>
        /// 网页密码登录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Terminal]
        public async Task<ResponseModel<WebAppIdentityModel>> WebAppLoginByPassword(WebAppPasswordLoginPostData data)
        => new(await loginService.WebAppLoginByPasswordAsync(data.Account, data.Password));


        /// <summary>
        /// 网页密码登录
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [UserToken]
        public async Task<ResponseModel> WebAppLogout()
        {
            await logoutService.WebAppLogoutAsync();
            return new();
        }


        /// <summary>
        /// 重置密码（P0-A4）
        /// 本人重置：必须提供原密码；管理员重置他人：UserId 指向目标用户。
        /// 密码走请求体，不再放在 URL 中。
        /// </summary>
        /// <param name="data">重置密码参数</param>
        /// <returns></returns>
        [HttpPost]
        [UserToken]
        public async Task<ResponseModel> WebAppResetPassword(WebAppResetPasswordPostData data)
        {
            if (data == null)
            {
                throw MessageException.Get(MethodBase.GetCurrentMethod(), "参数不能为空");
            }
            await logoutService.WebAppResetPasswordAsync(data.NewPassword, data.UserId, data.OldPassword);
            return new();
        }
    }
}
