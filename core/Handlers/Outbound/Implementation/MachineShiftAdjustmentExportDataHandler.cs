using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;


public interface IMachineShiftAdjustmentExportDataHandler : IExportDataHandler<MachineShiftDto> { }

public class MachineShiftAdjustmentExportDataHandler : IMachineShiftAdjustmentExportDataHandler
{
    private readonly IMachineShiftDao _machineShiftDao;
    private readonly IMachineShiftGroupingService _machineShiftGroupingService;
    private readonly ITransactDao _transactDao;
    private readonly ILogger<MachineShiftAdjustmentExportDataHandler> _logger;

    public MachineShiftAdjustmentExportDataHandler(IMachineShiftDao machineShiftDao, IMachineShiftGroupingService machineShiftGroupingService,
        ITransactDao transactDao,
        ILogger<MachineShiftAdjustmentExportDataHandler> logger)
    {
        _machineShiftDao = machineShiftDao;
        _machineShiftGroupingService = machineShiftGroupingService;
        _transactDao = transactDao;
        _logger = logger;
    }

    public async Task<List<ExportData<MachineShiftDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        return new List<ExportData<MachineShiftDto>>();
    }

    public async Task<List<ExportData<MachineShiftDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {

        _logger.LogInformation("Getting the real time data export for machine shift adjustments with offset {eventListenerStatus.Pointer} for Next {eventListener.BatchSize} Rows", eventListenerStatus.Pointer, eventListener.BatchSize);
        return await ProcessDataForExport(eventListener, eventListenerStatus, exportTransaction);
        
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<MachineShiftDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<MachineShiftDto>> data)
    {
        return true;
    }

    internal async Task<List<ExportData<MachineShiftDto>>> ProcessDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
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
            return new List<ExportData<MachineShiftDto>>(); // Return empty list if transactions found
        }

        string inClause = string.Join(", ", transactionList.Select(t => $"'{t.ModifiedAreaLink}'")); 

        EventListenerQueryDto _EventListenerMachineShiftAdjQueryDto = eventListener.EventListenerQueries?.FirstOrDefault(query => query.Name == "machineshiftadjustment");
        string cMachineShiftAdjQuery = _EventListenerMachineShiftAdjQueryDto?.Query ?? string.Empty;


        if (string.IsNullOrEmpty(cMachineShiftAdjQuery))
        {
            _logger.LogWarning("Machine Shift Adjustment query is not defined in the event listener configuration.");
        }

        string _MachineShiftAdjQuery = cMachineShiftAdjQuery.Replace("parameterPlaceholders", $"{inClause}");
        
        var rawData = await _machineShiftDao.GetRawMachineShftData(_MachineShiftAdjQuery);
        List<ExportData<MachineShiftDto>> machineShifts = _machineShiftGroupingService.GroupAndMap(rawData);

        var _readtransactions = _transactions.Select(o => new { o.Data.TransactionLink}).Distinct().ToList();
        eventListenerStatus.lastreadindex = _readtransactions?.Max(x => x.TransactionLink) ?? eventListenerStatus.lastreadindex; 

        return machineShifts; 
    }
}