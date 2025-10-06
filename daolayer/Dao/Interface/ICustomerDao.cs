using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface ICustomerDao : IScopedService
{
    Task<List<ExportData<CustomerDto>>> GetAllCustomers(string query);
    Task<List<ExportData<CustomerDto>>> GetAllCustomersData(string query);
}