using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.core.repo;

namespace corr.integration.core.handler;


public interface IConvertingProductionsExportDataHandler : IExportDataHandler<ConvertingProductionsDto> { }

public class ConvertingProductionsExportDataHandler : IConvertingProductionsExportDataHandler
{
    private readonly IConvertingProductionDao _convertingProductionDao;
    private readonly IPSTransactionRepo _psTransactionRepo;

    public ConvertingProductionsExportDataHandler(IConvertingProductionDao convertingProductionDao, IPSTransactionRepo psTransactionRepo)
    {
        _convertingProductionDao = convertingProductionDao;
        _psTransactionRepo = psTransactionRepo;
    }

    public async Task<List<ExportData<ConvertingProductionsDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        var (transQuery, subQueries) = CoreUtils.GetQueries(eventListener, eventListenerStatus, "convertingproduction", "convertingdown", "convertingwaste");

        var result = await _convertingProductionDao.GetAllConvertingProductions(transQuery, subQueries);
        if (result.Count == 0)
        {
            await CoreUtils.UpdateTransactionProcessed(transQuery, _psTransactionRepo);
            return result;
        }

        return result;
    }

    public async Task<List<ExportData<ConvertingProductionsDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        var (transQuery, subQueries) = CoreUtils.GetQueries(eventListener, eventListenerStatus, "convertingproduction", "convertingdown", "convertingwaste");

        var result = await _convertingProductionDao.GetAllConvertingProductions(transQuery, subQueries);
        if (result.Count == 0)
        {
            await CoreUtils.UpdateTransactionProcessed(transQuery, _psTransactionRepo);
            return result;
        }

        return result;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ConvertingProductionsDto>> data)
    {
        return await CoreUtils.UpdateTransactionProcessed(data, _psTransactionRepo);
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ConvertingProductionsDto>> data)
    {
        return await CoreUtils.UpdateTransactionProcessed(data, _psTransactionRepo);
    }
}