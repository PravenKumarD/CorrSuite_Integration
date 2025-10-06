using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IUsersDao : IScopedService
{
    Task<List<ExportData<UsersDto>>> GetAllUsers(string query);
}