using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IReportOrderStatusDao : IScopedService 
{
    Task<List<ExportData<ReportOrderStatusDto>>> GetAllReportOrderStatuses(string transQuery, string reportOrderStatusQuery);
}