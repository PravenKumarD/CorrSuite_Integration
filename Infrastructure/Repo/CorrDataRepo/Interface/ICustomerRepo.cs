using corr.integration.common.model;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface ICustomerRepo : IScopedService
{
    Task<List<CustomerDto>> UpdateCustomerAsync(List<CustomerDto> CustomersDto);
    Task<ResponsePayload> ImportCustomer(CustomerImportDto CustomersDto);

    public CustomerDto GetCustomers(int id);
}