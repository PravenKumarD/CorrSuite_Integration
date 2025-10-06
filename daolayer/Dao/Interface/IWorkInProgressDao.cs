using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IWorkInProgressDao : IScopedService 
{
    Task<List<ExportData<WorkInProgressDto>>> GetWorkInProgressDao(string transQuery, string wipQuery);
}