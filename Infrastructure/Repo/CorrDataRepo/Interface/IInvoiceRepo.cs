using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IInvoiceRepo : IScopedService
{
    Task<List<InvoiceDto>> UpdateInvoiceAsync(List<InvoiceDto> InvoicesDto);
}