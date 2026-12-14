using AFAS.Authorization;
using AFAS.Authorization.AuthInfos;
using AFAS.Authorization.Enums;
using AFAS.Entity;
using Microsoft.EntityFrameworkCore;
using Mr1Ceng.Util;
using System.Reflection;

namespace AFAS.Business.Account;

/// <summary>
/// 【UserToken】用户登录
/// </summary>
public class UserLogoutService : UserTokenAuthorization, IUserLogoutService
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="authInfo"></param>
    public UserLogoutService(IAuthInfo authInfo) : base(authInfo)
    {
    }

    #region 网页密码登录

    /// <summary>
    /// 网页退出登录
    /// </summary>
    /// <returns></returns>
    public async Task WebAppLogoutAsync()
    {
        await UserTokenHelper.RemoveUserTokenByUserIdAsync(userIdentity.UserId);
    }

    #endregion

    #region 重置密码

    /// <summary>
    /// 重置密码（P0-A4）
    /// 规则：本人改密必须校验原密码；管理员可重置他人的密码；
    /// 非管理员只能重置学生；老师/管理员的密码只能由开发者重置。
    /// </summary>
    /// <param name="newPassword">新密码</param>
    /// <param name="userId">目标用户，为空表示本人</param>
    /// <param name="oldPassword">原密码，本人改密时必填</param>
    public async Task WebAppResetPasswordAsync(string newPassword, string userId = "", string oldPassword = "")
    {
        if (string.IsNullOrWhiteSpace(newPassword))
        {
            throw MessageException.Get(MethodBase.GetCurrentMethod(), "新密码不能为空");
        }
        if (newPassword.Length > 32)
        {
            throw MessageException.Get(MethodBase.GetCurrentMethod(), "密码不能超过32位");
        }

        var changeUserId = string.IsNullOrEmpty(userId) ? userIdentity.UserId : userId;
        var isSelf = changeUserId == userIdentity.UserId;

        BUser user;
        using (var context = new AfasContext())
        {
            user = await context.BUsers.FirstOrDefaultAsync(x => x.UserId == changeUserId);
            if (user == null)
            {
                throw MessageException.Get(MethodBase.GetCurrentMethod(), "用户不存在");
            }

            if (isSelf)
            {
                //本人改密：必须提供并校验原密码
                if (string.IsNullOrEmpty(oldPassword))
                {
                    throw MessageException.Get(MethodBase.GetCurrentMethod(), "请输入原密码");
                }
                if (!PasswordHelper.Verify(oldPassword, user.Password))
                {
                    throw MessageException.Get(MethodBase.GetCurrentMethod(), "原密码不正确");
                }
            }
            else
            {
                //重置他人密码：必须是管理端用户，且不能越级重置老师/管理员
                if (!isStaffUser)
                {
                    throw MessageException.Get(MethodBase.GetCurrentMethod(), "没有权限修改他人密码");
                }
                if (user.Role == RoleEnum.TEACHER.ToString() && !userIdentity.IsDeveloper)
                {
                    throw MessageException.Get(MethodBase.GetCurrentMethod(), "只有管理员可以重置老师/管理员的密码");
                }
            }

            //更新密码
            user.Password = PasswordHelper.Encrypt(newPassword);
            context.BUsers.Update(user);
            await context.SaveChangesAsync();
        }

        //改密后使该用户的登录态失效
        await UserTokenHelper.RemoveUserTokenByUserIdAsync(changeUserId);
    }

    #endregion
}
