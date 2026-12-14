using AFAS.Models.Account;

namespace AFAS.Business.Account;

/// <summary>
/// 【Terminal】药职人平台用户登录
/// </summary>
public interface IUserLogoutService
{
    #region 网页端退出登录

    /// <summary>
    /// 网页密码登录
    /// </summary>
    /// <param name="account"></param>
    /// <param name="password"></param>
    /// <returns></returns>
    Task WebAppLogoutAsync();

    #endregion

    #region 重置密码

    /// <summary>
    /// 根据用户Id重置密码（本人需提供原密码）
    /// </summary>
    /// <param name="newPassword">新密码</param>
    /// <param name="userId">目标用户，为空表示本人</param>
    /// <param name="oldPassword">原密码，本人改密时必填</param>
    Task WebAppResetPasswordAsync(string newPassword, string userId = "", string oldPassword = "");

    #endregion
}
