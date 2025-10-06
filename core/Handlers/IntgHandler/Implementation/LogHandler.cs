using System.IO.Compression;
using app.logging.common;
using corr.integration.common;
using corr.integration.domain;
using Google.Protobuf.WellKnownTypes;
using Microsoft.Extensions.Logging;
using Serilog;

namespace corr.integration.intg.handler;

public class LogHandler : ILogHandler
{
    private readonly ILogger<LogHandler> _logger;

    public LogHandler(ILogger<LogHandler> logger)
    {
        _logger = logger;
    }
    public async Task<ApiResponse<List<LogFileMetadata>>> ListLogFiles()
    {
        try
        {
            var logsFolder = SerilogConfig.GetLogsFolder();

            if (!Directory.Exists(logsFolder))
            {
                _logger.LogWarning("Logs folder does not exist.");
                return null;
            }

            List<LogFileMetadata> logFiles = Directory.GetFiles(logsFolder)
                .Select(filePath => new FileInfo(filePath))
                .Select(fileInfo =>
                {
                    var fileName = Path.GetFileName(fileInfo.FullName);
                    return new LogFileMetadata
                    {
                        FileName = fileName,
                        Size = fileInfo.Length,
                        LastModified = fileInfo.LastWriteTimeUtc,
                        TimeDiffDelta = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - new DateTimeOffset(fileInfo.LastWriteTimeUtc).ToUnixTimeMilliseconds(),
                    };
                }).OrderByDescending(c => c.LastModified).ToList();

            return new ApiResponse<List<LogFileMetadata>>
            {
                Data = logFiles
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while listing log files metadata.");
            return null;
        }
    }
    public string GetLogFileContent(string filename, long lines)
    {
        if (string.IsNullOrEmpty(filename))
        {
            _logger.LogWarning("No log files specified for getting Content");
            return null;
        }
        var logFilePath = GetDownloadLogFilePath(filename);
        // Read Last lines from the log file
        if (string.IsNullOrEmpty(logFilePath) || !File.Exists(logFilePath))
        {
            _logger.LogWarning("Log file not found: {LogFileName}", filename);
            return null;
        }
        try
        {
            var linesToRead = lines > 0 ? (int)lines : 100; // Default to 100 lines if not specified
            var logLines = ReadLastLinesShared(logFilePath, linesToRead);
            // Iterate through the lines and replace [INF] with <span class='log-info'>[INF]</span>
            logLines = logLines.Select(line =>
            {
                if (line.Contains("[INF]"))
                {
                    // return line.Replace("[INF]", "<span class='log-info'>[INF]</span>");
                    return $"<span class='log-info'>{line}</span>";
                }
                else if (line.Contains("[ERR]"))
                {
                    return $"<span class='log-error'>{line}</span>";
                }
                else if (line.Contains("[WRN]"))
                {
                    return $"<span class='log-warn'>{line}</span>";
                }
                else if (line.Contains("[DBG]"))
                {
                    return $"<span class='log-debug'>{line}</span>";
                }
                else if (line.Contains("[FTL]"))
                {
                    return $"<span class='log-fatal'>{line}</span>";
                }
                return line;
            });

            return string.Join(Environment.NewLine, logLines);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while reading log file content: {LogFileName}", filename);
            return null;
        }
    }

    public string CreateLogZipForMultipleLogs(List<string> fileNames)
    {
        if (fileNames == null || fileNames.Count == 0)
        {
            _logger.LogWarning("No log files specified for zipping.");
            return null;
        }

        var tempZipFilePath = Path.Combine(Path.GetTempPath(), $"logs_{Guid.NewGuid()}.zip");

        try
        {
            using (var zipStream = File.Create(tempZipFilePath))
            using (var zip = new ZipArchive(zipStream, ZipArchiveMode.Create))
            {
                foreach (var logFileName in fileNames)
                {
                    if (!string.IsNullOrEmpty(logFileName))
                    {
                        string logPath = Path.Combine(SerilogConfig.GetLogsFolder(), logFileName);
                        if (File.Exists(logPath))
                        {
                            using (var fileStream = new FileStream(logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                            {
                                var zipEntry = zip.CreateEntry(Path.GetFileName(logFileName), CompressionLevel.Optimal);
                                using (var entryStream = zipEntry.Open())
                                {
                                    fileStream.CopyTo(entryStream);
                                }
                            }
                        }
                        else
                        {
                            _logger.LogWarning("Log file not found or invalid: {LogFileName}", logFileName);
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Log file invalid: {LogFileName}", logFileName);
                    }
                }
            }

            return tempZipFilePath;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating the zip file for multiple log files.");
            return null;
        }
    }

    private string GetDownloadLogFilePath(string fileName)
    {
        try
        {
            var logsFolder = SerilogConfig.GetLogsFolder();
            var filePath = Path.Combine(logsFolder, fileName);

            if (File.Exists(filePath))
            {
                return filePath;
            }

            _logger.LogWarning($"Log file not found: {fileName}");
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error while retrieving log file path for: {fileName}");
            return null;
        }
    }
    private IEnumerable<string> ReadLastLinesShared(string path, int lineCount)
    {
        var lines = new LinkedList<string>();

        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        using (var reader = new StreamReader(fs))
        {
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                lines.AddLast(line);

                if (lines.Count > lineCount)
                    lines.RemoveFirst();
            }
        }

        return lines;
    }
}