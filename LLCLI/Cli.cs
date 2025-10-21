using System.Reflection;
using DotNetCampus.Cli;
using DotNetCampus.Cli.Compiler;
using LLCLI.Assets;
using LLCLI.Helpers;

namespace LLCLI;

[Command]
public class DefaultOptions : ICommandHandler
{
    /// <summary>
    /// 游戏位置
    /// </summary>
    [Option('p', "path", Description = "游戏位置（默认从注册表检测）")]
    public string? Path { get; set; }

    /// <summary>
    /// 汉化包路径
    /// </summary>
    [Option('z', "pack", Description = "汉化包路径（不会检测更新和下载）")]
    public string? Pack { get; init; }

    [Option('v', "verbose", Description = "输出详细信息")]
    public bool IsVerbose { get; init; }

    [Option('a', "api", Description = "API 类型")]
    public ApiProviderType Api { get; init; } = ApiProviderType.Custom;

    [Option(
        shortName: 'u',
        longName: "url",
        Description = $$"""
            完整的 API 地址
            {{{nameof(Url)}}}
            """
    )]
    public string? Url { get; init; }

    [Option('k', "key", Description = "MirrorChyan 的 CDK，或作为 API 密钥")]
    public string? Key { get; init; }

    [Option('V', "version", Description = "版本")]
    public bool ShowVersion { get; init; }

    public async Task<int> RunAsync()
    {
        if (ShowVersion)
        {
            ShowVersionMethod();
            return 0;
        }

        Console.WriteLine(BuiltIn.AppGreeting);

        Path ??= PathHelper.DetectSteamGamePath();

        switch (this)
        {
            case { Pack: not null }:
                Decompress();
                break;
            case { Url: not null }:
                break;
        }
        static void Decompress()
        {
            throw new NotImplementedException();
        }

        static void ShowVersionMethod()
        {
            var assembly = Assembly.GetEntryAssembly();
            var versionAttribute =
                assembly?.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
            Console.WriteLine(
                versionAttribute?.InformationalVersion ?? throw new NotImplementedException()
            );
        }

        throw new NotImplementedException();
    }
}

public enum ApiProviderType
{
    Custom,
    GitHub,
    MirrorChyan,
}
