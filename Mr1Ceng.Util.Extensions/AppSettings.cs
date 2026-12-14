using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;

namespace Mr1Ceng.Util.Extensions;

/// <summary>
/// 应用程序设置
/// </summary>
public class AppSettings
{
    /// <summary>
    /// 配置信息
    /// </summary>
    public static IConfiguration Configuration { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    static AppSettings()
    {
        //先加载 appsettings.json，再叠加 appsettings.{Environment}.json 与环境变量，
        //否则 appsettings.Development.json 永远不会生效（Swagger 等开关无法按环境区分）
        var environmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

        var appPath = Directory.GetCurrentDirectory();
        if (File.Exists(Path.Combine(appPath, "appsettings.json")))
        {
            Configuration = Build(appPath, environmentName);
            return;
        }

        var solutionPath = Directory.GetParent(appPath)?.FullName;
        if (solutionPath != null && File.Exists(Path.Combine(solutionPath, "appsettings.json")))
        {
            Configuration = Build(solutionPath, environmentName);
            return;
        }

        throw new Exception("未找到“appsettings.json”文件");
    }

    /// <summary>
    /// 构建配置：appsettings.json → appsettings.{环境}.json → 环境变量
    /// </summary>
    /// <param name="basePath">配置文件所在目录</param>
    /// <param name="environmentName">宿主环境名称</param>
    /// <returns>配置对象</returns>
    private static IConfiguration Build(string basePath, string environmentName)
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .Add(new JsonConfigurationSource
            {
                Path = "appsettings.json",
                ReloadOnChange = true
            });

        if (!string.IsNullOrWhiteSpace(environmentName))
        {
            builder.Add(new JsonConfigurationSource
            {
                Path = $"appsettings.{environmentName}.json",
                Optional = true,
                ReloadOnChange = true
            });
        }

        return builder.Build();
    }

    /// <summary>
    /// 获取 appsettings.json 配置节的值
    /// </summary>
    /// <param name="sectionName">配置节名称，如果子节点，用“:”分割</param>
    /// <returns></returns>
    public static string GetValue(string sectionName) => GetString.FromObject(Configuration.GetSection(sectionName).Value);
}
