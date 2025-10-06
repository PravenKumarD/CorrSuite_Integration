using System.Data;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Text.Json.Nodes;
using corr.ctidb.dbcontext;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.ctidb.model;
using corr.integration.domain;
using corr.integration.infrastructure;
using corr.integration.infrastructure.ctidbrepo;
using CTI.RollStockManagementService.Utilities;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
using static corr.integration.ctidb.model.Representative;
using static corr.integration.infrastructure.Units;

namespace corr.integration.daolayer;

public class CustomerDao : ICustomerDao
{
    IDbConnection _connection;
    private readonly HttpClient _httpClient;
    private IConfiguration _configuration;
    private CorrDataDbContext dbContext;
    ICustomerRepo customerRepo;

    public CustomerDao(ICorrBizDBConnection connection, HttpClient httpClient, IConfiguration configuration, CorrDataDbContext ctiDbContext, ICustomerRepo _customerRepo)
    {
        _connection = connection.GetSqlConnection();
        _httpClient = httpClient;
        _configuration = configuration;
        dbContext = ctiDbContext;
        customerRepo = _customerRepo;
    }

    public async Task<List<ExportData<CustomerDto>>> GetAllCustomers(string query)
    {
        var result = (await _connection.QueryAsync<CustomerDto>(query)).ToList();

        return result.Select(x =>
        {
            return new ExportData<CustomerDto>
            {
                Data = GetCustomerSync(x)                            
            };
        }).ToList();
    }

    public async Task<List<ExportData<CustomerDto>>> GetAllCustomersData(string query)
    {
        var result = (await _connection.QueryAsync<CustomerDto>(query)).ToList();

        return result.Select(x =>
        {
            var _allData = GetCustomerSync(x);
            return new ExportData<CustomerDto>
            {
                Data = _allData == null ? x : _allData
            };
        }).ToList();

    }

    private CustomerDto GetCustomerSync(CustomerDto x)
    {
        try
        {
            return customerRepo.GetCustomers(x.CustomerLink.GetValueOrDefault());                        
//RepStatus
        }
        catch (Exception ex)
        {            
            throw new Exception($"Error fetching customer data: {ex.Message}", ex);
        }
    }

}