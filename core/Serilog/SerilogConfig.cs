using Grpc.Core;
using Microsoft.Extensions.Configuration;
using Serilog;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;

namespace app.logging.common;

public static class SerilogConfig
{
    private static string _logsDir = "../Logs";
    public static class LogComponentName
    {
        public const string API = "api";
        public const string DATA_BRIDGE = "app.databridge";
        public const string DATA_EXPORTER = "app.dataexporter";
        public const string NOTIFICATION = "app.notification";
    }

    public static class LogLevel
    {
        public const string DEBUG = "Debug";
        public const string INFO = "Information";
        public const string WARN = "Warning";
        public const string ERROR = "Error";
        public const string FATAL = "Fatal";
    }

    public static string GetLogsFolder()
    {
        return _logsDir;
    }

    public static void Configure(string appname, string level, bool isWindows = false)
    {
        if (isWindows)
        {
            _logsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CorrIntg", "Logs");
        }

        if (!Directory.Exists(_logsDir))
        {
            Directory.CreateDirectory(_logsDir);
        }
        var _logger = new LoggerConfiguration()
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
            .WriteTo.File($"{_logsDir}/{appname}.log",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 10, shared: true);
        switch (level)
        {
            case LogLevel.DEBUG:
                _logger.MinimumLevel.Debug();
                break;
            case LogLevel.INFO:
                _logger.MinimumLevel.Information();
                break;
            case LogLevel.WARN:
                _logger.MinimumLevel.Warning();
                break;
            case LogLevel.ERROR:
                _logger.MinimumLevel.Error();
                break;
            case LogLevel.FATAL:
                _logger.MinimumLevel.Fatal();
                break;
            default:
                _logger.MinimumLevel.Information();
                break;
        }

        Log.Logger = _logger.CreateLogger();
        Console.SetOut(new SerilogTextWriter());
        Log.Information($"Created Logs Folder At ${_logsDir}");
    }

    public static void LogTestMessages()
    {
        Log.Information("This is an information message.");
        Log.Debug("This is a debug message.");
        Log.Warning("This is a warning message.");
        Log.Error("This is an error message.");
        Log.Fatal("This is a fatal message.");
        Log.Information("Logging test messages completed successfully.");
    }
}

public class SerilogTextWriter : TextWriter
{
    public override Encoding Encoding => Encoding.UTF8;

    public override void WriteLine(string? value)
    {
        if (!string.IsNullOrEmpty(value))
            Log.Information(value);
    }

    public override void Write(char value)
    {
        // Optionally buffer and write lines, or ignore single chars
    }
}