using AFAS.Authorization;
using AFAS.Authorization.Attributes;
using AFAS.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mr1Ceng.Util;
using System.Data;
using WingWell.WebApi.Platform;

namespace AFAS.Controllers
{
    [UserToken]
    [ApiController]
    [ApiExplorerSettings(GroupName = WebApiConfig.Basic)]
    [Route("[controller]/[action]")]
    public class BasicController : ControllerBase
    {
        private readonly IAuthInfo authInfo;
        private readonly ILogger<BasicController> _logger;

        public BasicController(IAuthInfo authInfo, ILogger<BasicController> logger)
        {
            this.authInfo = authInfo;
            _logger = logger;
        }

        /// <summary>
        /// 是否管理端用户（老师或开发者）
        /// </summary>
        private bool IsStaff => authInfo.UserIdentity.IsStaff || authInfo.UserIdentity.IsDeveloper;

        /// <summary>
        /// 当前登录用户编码
        /// </summary>
        private string CurrentUserId => authInfo.UserIdentity.UserId;

        /// <summary>
        /// 用户列表脱敏（P0-A9/A12）：学生只能拿到自己；任何角色都拿不到口令哈希
        /// </summary>
        /// <param name="users">用户列表</param>
        /// <returns>脱敏后的用户列表</returns>
        private List<BUser> Sanitize(List<BUser> users)
        {
            if (!IsStaff)
            {
                users = users.Where(x => x.UserId == CurrentUserId).ToList();
            }
            foreach (var user in users)
            {
                user.Password = "";
            }
            return users;
        }

        /// <summary>
        /// 获取评估标准列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<BEvaluationStandard>>> GetEvaluationStandardListAsync()
        {
            var result = new List<BEvaluationStandard>();
            using (var context = new AfasContext())
            {
                result = await context.BEvaluationStandards.ToListAsync();
            }
            return new(result);
        }

        /// <summary>
        /// 获取字典列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<BDictionary>>> GetDictionaryListAsync()
        {
            var result = new List<BDictionary>();
            using (var context = new AfasContext())
            {
                result = await context.BDictionaries.ToListAsync();
            }
            return new(result);
        }


        /// <summary>
        /// 获取字典信息
        /// </summary>
        /// <returns></returns>
        [HttpPost("{dictionaryId}")]
        public async Task<ResponseModel<List<BDictionaryItem>>> GetDictionaryItemListAsync(string dictionaryId)
        {
            var result = new List<BDictionaryItem>();
            using (var context = new AfasContext())
            {
                result = await context.BDictionaryItems.Where(x => x.DictionaryId == dictionaryId).ToListAsync();
            }
            return new(result);
        }

        /// <summary>
        /// 获取用户列表by角色
        /// </summary>
        /// <returns></returns>
        [HttpPost("{role}")]
        public async Task<ResponseModel<List<BUser>>> GetUserListByRoleAsync(string role)
        {
            var result = new List<BUser>();
            using (var context = new AfasContext())
            {
                result = await context.BUsers.Where(x => x.Role == role).ToListAsync();
            }
            return new(Sanitize(result));
        }


        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<BUser>>> GetUserListAsync()
        {
            var result = new List<BUser>();
            using (var context = new AfasContext())
            {
                result = await context.BUsers.ToListAsync();
            }
            return new(Sanitize(result));
        }
    }
}
