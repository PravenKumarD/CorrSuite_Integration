using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.core.repo;

namespace corr.integration.core.handler;


public interface ICorrugatorProductionsExportDataHandler : IExportDataHandler<CorrugatorProductionsDto> { }

public class CorrugatorProductionsExportDataHandler : ICorrugatorProductionsExportDataHandler
{
    private readonly ICorrugatorProductionDao _corrugatorProductionDao;
    private readonly IPSTransactionRepo _psTransactionRepo;

    public CorrugatorProductionsExportDataHandler(ICorrugatorProductionDao corrugatorProductionDao, IPSTransactionRepo psTransactionRepo)
    {
        _corrugatorProductionDao = corrugatorProductionDao;
        _psTransactionRepo = psTransactionRepo;
    }

    public async Task<List<ExportData<CorrugatorProductionsDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        var (transQuery, subQueries) = CoreUtils.GetQueries(eventListener, eventListenerStatus, "corrproduction", "corrdown", "corrwaste");

        var result = await _corrugatorProductionDao.GetAllCorrugatorProductions(transQuery, subQueries);
        if (result.Count == 0)
        {
            await CoreUtils.UpdateTransactionProcessed(transQuery, _psTransactionRepo);
            return result;
        }

        return result;
    }

    public async Task<List<ExportData<CorrugatorProductionsDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        var (transQuery, subQueries) = CoreUtils.GetQueries(eventListener, eventListenerStatus, "corrproduction", "corrdown", "corrwaste");

        var result = await _corrugatorProductionDao.GetAllCorrugatorProductions(transQuery, subQueries);
        if (result.Count == 0)
        {
            await CoreUtils.UpdateTransactionProcessed(transQuery, _psTransactionRepo);
            return result;
        }

        return result;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<CorrugatorProductionsDto>> data)
    {
        return await CoreUtils.UpdateTransactionProcessed(data, _psTransactionRepo);
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<CorrugatorProductionsDto>> data)
    {
        return await CoreUtils.UpdateTransactionProcessed(data, _psTransactionRepo);
    }
}