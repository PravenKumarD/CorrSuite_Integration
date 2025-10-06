using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.core.repo;
using System.Linq;

namespace corr.integration.core.handler;


public interface IReportOrderStatusExportDataHandler : IExportDataHandler<ReportOrderStatusDto> { }

public class ReportOrderStatusExportDataHandler : IReportOrderStatusExportDataHandler
{
    private readonly IReportOrderStatusDao _reportOrderStatusDao;
    private readonly IPSTransactionRepo _psTransactionRepo;

    public ReportOrderStatusExportDataHandler(IReportOrderStatusDao reportOrderStatusDao, IPSTransactionRepo psTransactionRepo)
    {
        _reportOrderStatusDao = reportOrderStatusDao;
        _psTransactionRepo = psTransactionRepo;
    }

    public async Task<List<ExportData<ReportOrderStatusDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string transQuery = eventListener?.EventListenerConfig?.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener?.BatchSize} ROWS ONLY";

        EventListenerQueryDto? _EventListenerOrderQueryDto = eventListener?.EventListenerQueries?.FirstOrDefault(query => query?.Name == "reportorderstatus");
        var reportorderstatusQuery = _EventListenerOrderQueryDto?.Query ?? string.Empty;
        
        var result = await _reportOrderStatusDao.GetAllReportOrderStatuses(transQuery, reportorderstatusQuery);
        if (result.Count == 0)
        {
            await CoreUtils.UpdateTransactionProcessed(transQuery, _psTransactionRepo);
            return result;
        }

        return result;
    }

    public async Task<List<ExportData<ReportOrderStatusDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string transQuery = eventListener?.EventListenerConfig?.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener?.BatchSize} ROWS ONLY";

        EventListenerQueryDto? _EventListenerOrderQueryDto = eventListener?.EventListenerQueries?.FirstOrDefault(query => query?.Name == "reportorderstatus");
        var reportorderstatusQuery = _EventListenerOrderQueryDto?.Query ?? string.Empty;

        var result = await _reportOrderStatusDao.GetAllReportOrderStatuses(transQuery, reportorderstatusQuery);
        if (result.Count == 0)
        {
            await CoreUtils.UpdateTransactionProcessed(transQuery, _psTransactionRepo);
            return result;
        }

        return result;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ReportOrderStatusDto>> data)
    {
        return await CoreUtils.UpdateTransactionProcessed(data, _psTransactionRepo);
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ReportOrderStatusDto>> data)
    {
        return await CoreUtils.UpdateTransactionProcessed(data, _psTransactionRepo);
    }
}