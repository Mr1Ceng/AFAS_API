using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace Mr1Ceng.Util;

/// <summary>
/// 密码工具类
/// </summary>
/// <remarks>
/// 新口令使用 PBKDF2-SHA256（每用户独立随机盐 + 迭代），格式：
/// <c>PBKDF2$迭代次数$盐(Base64)$哈希(Base64)</c>。
/// 历史口令为 <c>SHA256(seed_password)</c> 全大写十六进制，仍可通过 <see cref="Verify"/> 校验，
/// 并由 <see cref="NeedsUpgrade"/> 判定需要在登录成功时升级。
/// </remarks>
public class PasswordHelper
{
    #region 常量

    /// <summary>
    /// 新口令格式前缀
    /// </summary>
    private const string Prefix = "PBKDF2";

    /// <summary>
    /// 历史口令的默认加密因子
    /// </summary>
    private const string DefaultSeed = "Mr1Ceng";

    /// <summary>
    /// 迭代次数
    /// </summary>
    private const int Iterations = 100_000;

    /// <summary>
    /// 盐长度（字节）
    /// </summary>
    private const int SaltSize = 16;

    /// <summary>
    /// 哈希长度（字节）
    /// </summary>
    private const int KeySize = 32;

    #endregion

    #region Encrypt

    /// <summary>
    /// 生成密码的密文（PBKDF2-SHA256，随机盐）
    /// </summary>
    /// <param name="password">明文密码</param>
    /// <returns>加密后的密码</returns>
    public static string Encrypt(string password) => Encrypt(password, DefaultSeed);

    /// <summary>
    /// 生成密码的密文（PBKDF2-SHA256，随机盐）
    /// </summary>
    /// <param name="password">明文密码</param>
    /// <param name="seed">加密因子</param>
    /// <returns>加密后的密码</returns>
    public static string Encrypt(string password, string seed)
    {
        if (password == null)
        {
            throw MessageException.Get(MethodBase.GetCurrentMethod(), "密码不能为空");
        }

        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var key = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(GetMaterial(password, seed)),
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            KeySize);

        return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}";
    }

    #endregion

    #region Verify

    /// <summary>
    /// 校验明文密码与已存储的密文是否匹配（同时兼容历史 SHA256 口令）
    /// </summary>
    /// <param name="password">明文密码</param>
    /// <param name="storedPassword">已存储的密文</param>
    /// <returns>是否匹配</returns>
    public static bool Verify(string password, string storedPassword)
        => Verify(password, storedPassword, DefaultSeed);

    /// <summary>
    /// 校验明文密码与已存储的密文是否匹配（同时兼容历史 SHA256 口令）
    /// </summary>
    /// <param name="password">明文密码</param>
    /// <param name="storedPassword">已存储的密文</param>
    /// <param name="seed">历史口令的加密因子</param>
    /// <returns>是否匹配</returns>
    public static bool Verify(string password, string storedPassword, string seed)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedPassword))
        {
            return false;
        }

        if (IsPbkdf2(storedPassword))
        {
            return VerifyPbkdf2(password, storedPassword, seed);
        }

        // 历史格式：SHA256("seed_password")，全大写十六进制
        var legacy = Sha256Helper.Encrypt($"{seed}_{password}");
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(legacy),
            Encoding.UTF8.GetBytes(storedPassword.ToUpperInvariant()));
    }

    /// <summary>
    /// 已存储的密文是否为历史格式（需要升级）
    /// </summary>
    /// <param name="storedPassword">已存储的密文</param>
    /// <returns>需要升级返回 true</returns>
    public static bool NeedsUpgrade(string storedPassword)
        => !IsPbkdf2(storedPassword);

    #endregion

    #region 内部方法

    /// <summary>
    /// 是否为 PBKDF2 格式
    /// </summary>
    private static bool IsPbkdf2(string storedPassword)
        => storedPassword.StartsWith(Prefix + "$", StringComparison.Ordinal);

    /// <summary>
    /// 参与哈希的原始串（保持与历史口令一致的 "seed_password" 组合方式）
    /// </summary>
    private static string GetMaterial(string password, string seed) => $"{seed}_{password}";

    /// <summary>
    /// 校验 PBKDF2 密文
    /// </summary>
    private static bool VerifyPbkdf2(string password, string storedPassword, string seed)
    {
        var parts = storedPassword.Split('$');
        if (parts.Length != 4)
        {
            return false;
        }
        if (!int.TryParse(parts[1], out var iterations) || iterations <= 0)
        {
            return false;
        }

        byte[] salt;
        byte[] expected;
        try
        {
            salt = Convert.FromBase64String(parts[2]);
            expected = Convert.FromBase64String(parts[3]);
        }
        catch (FormatException)
        {
            return false;
        }

        var actual = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(GetMaterial(password, seed)),
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            expected.Length);

        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    #endregion
}
