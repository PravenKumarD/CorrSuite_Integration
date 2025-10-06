using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;

namespace corr.integration.core.handler;


public interface ICustomerExportDataHandler : IExportDataHandler<CustomerDto> { }

public class CustomerExportDataHandler : ICustomerExportDataHandler
{
    private readonly ICustomerDao _customerDao;
    private readonly ICustomerRepo _customerRepo;

    public CustomerExportDataHandler(ICustomerDao customerDao, ICustomerRepo customerRepo)
    {
        _customerDao = customerDao;
        _customerRepo = customerRepo;
    }

    public async Task<List<ExportData<CustomerDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<CustomerDto>> customers = await _customerDao.GetAllCustomers(_query);
        return customers;
    }

    public async Task<List<ExportData<CustomerDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<CustomerDto>> customers = await _customerDao.GetAllCustomersData(_query);
        
        return customers;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<CustomerDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<CustomerDto>> data)
    {
        var CustomersDto = data.Select(x => { return x.Data; }).ToList();
        List<CustomerDto> _CustomersDto = await _customerRepo.UpdateCustomerAsync(CustomersDto);
        return true;
    }
}