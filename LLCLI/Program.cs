using DotNetCampus.Cli;
using DotNetCampus.Cli.Exceptions;
using LLCLI;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();
try
{
    var commandLine = CommandLine.Parse(args).AddHandler<DefaultOptions>().RunAsync();
}
catch (CommandLineParseException ex)
{
    // 无需处理
    Console.WriteLine(ex.Message);
    return 1;
}
catch (Exception e)
{
    // TODO: 日志记录
    Log.Logger.Error(e, "出现问题");
    return 1;
}
return 0;
