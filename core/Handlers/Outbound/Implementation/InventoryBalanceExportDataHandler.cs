using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;
public interface IInventoryBalanceExportDataHandler : IExportDataHandler<InventoryBalanceDto> { }

public class InventoryBalanceExportDataHandler : IInventoryBalanceExportDataHandler
{
    private readonly IInventoryBalanceDao _InvBalDao;
    private readonly ILogger<InventoryBalanceExportDataHandler> _logger;

    public InventoryBalanceExportDataHandler(IInventoryBalanceDao InvBalDao, ILogger<InventoryBalanceExportDataHandler> logger)
    {
        _InvBalDao = InvBalDao;
        _logger = logger;
    }

    public async Task<List<ExportData<InventoryBalanceDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        _logger.LogInformation("Getting the bulk data export for inventory balances with offset {eventListenerStatus.Pointer} for Next {eventListener.BatchSize} Rows", eventListenerStatus.Pointer, eventListener.BatchSize);
        return await ProcessDataForExport(eventListener, eventListenerStatus, exportTransaction, eventListenerStatus.Pointer);
    }

    public async Task<List<ExportData<InventoryBalanceDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        _logger.LogInformation("Getting the real time data export for inventory balances with offset {eventListenerStatus.Pointer} for Next {eventListener.BatchSize} Rows", eventListenerStatus.Pointer, eventListener.BatchSize);
        return await ProcessDataForExport(eventListener, eventListenerStatus, exportTransaction, 0);
    }

    internal async Task<List<ExportData<InventoryBalanceDto>>> ProcessDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction, int _pointer)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {_pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        string txnQuery = _query.Replace("parameterPlaceholders", $"{eventListenerStatus.lastreadindex.ToString()}");


        List<ExportData<InventoryBalanceDto>> InvBalances = await _InvBalDao.GetAllInventoryBalances(txnQuery);
        exportTransaction.TransactionCount = InvBalances.Count();
        if (InvBalances.Count == 0)
        {
            _logger.LogInformation("No Inventory Balances found in the query result.");
            return new List<ExportData<InventoryBalanceDto>>(); // Return empty list if no Inventory Balances found
        }        
        var _readtransactions = InvBalances.Select(o => new { o.Data.Transactionlink}).Distinct().ToList();
        eventListenerStatus.lastreadindex = _readtransactions?.Max(x => x.Transactionlink) ?? eventListenerStatus.lastreadindex; 
        return InvBalances;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<InventoryBalanceDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<InventoryBalanceDto>> data)
    {
        return true;
    }
}