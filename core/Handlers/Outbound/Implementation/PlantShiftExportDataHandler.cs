using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;

public interface IPlantShiftExportDataHandler : IExportDataHandler<AreaShiftDto> { }

public class PlantShiftExportDataHandler : IPlantShiftExportDataHandler
{
    private readonly IAreaShiftDao _areaShiftDao;
    private readonly ITransactDao _transactDao;
    private readonly ILogger<PlantShiftExportDataHandler> _logger;

    public PlantShiftExportDataHandler(IAreaShiftDao areaShiftDao, ITransactDao transactDao, ILogger<PlantShiftExportDataHandler> logger)
    {
        _areaShiftDao = areaShiftDao;
        _transactDao = transactDao;
        _logger = logger;
    }

    public async Task<List<ExportData<AreaShiftDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<AreaShiftDto>> areaShftDetails = await _areaShiftDao.GetAllAreaShft(_query);
        return areaShftDetails;
    }

    public async Task<List<ExportData<AreaShiftDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        _logger.LogInformation("Getting the real time data export for plant shifts with offset {eventListenerStatus.Pointer} for Next {eventListener.BatchSize} Rows", eventListenerStatus.Pointer, eventListener.BatchSize);
        return await ProcessDataForExport(eventListener, eventListenerStatus, exportTransaction);
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<AreaShiftDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<AreaShiftDto>> data)
    {
        return true;
    }
    
    internal async Task<List<ExportData<AreaShiftDto>>> ProcessDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    { 
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        string txnQuery = _query.Replace("parameterPlaceholders", $"{eventListenerStatus.lastreadindex.ToString()}");  
        List<ExportData<TransactDto>> _transactions = await _transactDao.GetAllTransactions(txnQuery);
        exportTransaction.TransactionCount = _transactions.Count();

        // Extract ModifiedAreaLink values and form an IN clause
        var transactionList = _transactions.Select(t => new { t.Data.ModifiedAreaLink }).Distinct().ToList();

        if (transactionList.Count == 0)
        {            
            _logger.LogInformation("No transactions found in the query result.");
            return new List<ExportData<AreaShiftDto>>(); // Return empty list if transactions found
        }

        string inClause = string.Join(", ", transactionList.Select(t => $"'{t.ModifiedAreaLink}'")); 

        EventListenerQueryDto _EventListenerPlantShiftQueryDto = eventListener.EventListenerQueries?.FirstOrDefault(query => query.Name == "plantshiftupdate");
        string cPlantShiftQuery = _EventListenerPlantShiftQueryDto?.Query ?? string.Empty;


        if (string.IsNullOrEmpty(cPlantShiftQuery))
        {
            _logger.LogWarning("Plant shift query is not defined in the event listener configuration.");
        }

        string _PlantShiftQuery = cPlantShiftQuery.Replace("parameterPlaceholders", $"{inClause}");

        List<ExportData<AreaShiftDto>> areaShftDetails = await _areaShiftDao.GetAllAreaShft(_PlantShiftQuery);
        
        var _readtransactions = _transactions.Select(o => new { o.Data.TransactionLink}).Distinct().ToList();
        eventListenerStatus.lastreadindex = _readtransactions?.Max(x => x.TransactionLink) ?? eventListenerStatus.lastreadindex; 

        return areaShftDetails;
    }
}