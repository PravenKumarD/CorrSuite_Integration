using corr.integration.common;
using corr.integration.domain;
using corr.integration.intg.entity;
using domain.DomainObjects.IntgEntity;
using eps.radius.common.Interface;

namespace corr.integration.intg.handler;

public interface ILogHandler : IScopedService
{
    Task<ApiResponse<List<LogFileMetadata>>> ListLogFiles();
    string CreateLogZipForMultipleLogs(List<string> fileNames);
    string GetLogFileContent(string filename, long lines);
}