using AFAS.Authorization.Models;
using Mr1Ceng.Util;
using System.Reflection;

namespace AFAS.Authorization.AuthInfos;

/// <summary>
/// UserToken授权业务类
/// </summary>
public class UserTokenAuthorization
{
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="authInfo"></param>
    protected UserTokenAuthorization(IAuthInfo authInfo)
    {
        auth = authInfo;
    }

    /// <summary>
    /// 请求对象
    /// </summary>
    private readonly IAuthInfo auth;

    /// <summary>
    /// 用户身份信息
    /// </summary>
    protected Identifier identifier => auth.Identifier;

    /// <summary>
    /// 终端信息
    /// </summary>
    protected TerminalData terminal => auth.Identifier.Terminal;

    /// <summary>
    /// 请求头数据
    /// </summary>
    protected ActionHeadData actionHead => auth.Identifier.ActionHead;

    /// <summary>
    /// UserIdentity 身份数据
    /// </summary>
    protected UserIdentity userIdentity => auth.UserIdentity;

    /// <summary>
    /// 用户Token身份信息
    /// </summary>
    protected UserTokenData userToken => auth.UserToken;

    /// <summary>
    /// 是否管理端用户（老师或开发者）
    /// </summary>
    protected bool isStaffUser => userIdentity.IsStaff || userIdentity.IsDeveloper;

    /// <summary>
    /// 要求管理端权限（老师或开发者）
    /// </summary>
    /// <param name="message">无权限时的提示</param>
    protected void EnsureStaff(string message = "没有权限执行该操作")
    {
        if (!isStaffUser)
        {
            throw MessageException.Get(MethodBase.GetCurrentMethod(), message);
        }
    }

    /// <summary>
    /// 要求"本人或管理端"权限
    /// </summary>
    /// <param name="userId">数据归属的用户编码</param>
    /// <param name="message">无权限时的提示</param>
    protected void EnsureSelfOrStaff(string userId, string message = "没有权限访问他人的数据")
    {
        if (!isStaffUser && userIdentity.UserId != userId)
        {
            throw MessageException.Get(MethodBase.GetCurrentMethod(), message);
        }
    }
}
