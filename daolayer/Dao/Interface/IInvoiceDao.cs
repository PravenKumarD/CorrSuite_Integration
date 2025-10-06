using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IInvoiceDao : IScopedService
{
    Task<List<ExportData<InvoiceDto>>> GetAllInvoices(string query);
    Task<List<ExportData<InvoiceDto>>> GetAllInvoicesData(string query);
}