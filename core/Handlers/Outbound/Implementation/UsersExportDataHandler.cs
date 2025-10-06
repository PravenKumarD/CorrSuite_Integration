using corr.integration.common;
using corr.integration.daolayer;
using corr.integration.domain;
using corr.integration.intg.entity;
using corr.integration.infrastructure.ctidbrepo;
using System.Security.Cryptography;
using System.Text;

namespace corr.integration.core.handler;

public interface IUsersExportDataHandler : IExportDataHandler<UsersDto> { }

public class UsersExportDataHandler : IUsersExportDataHandler
{
    private readonly IUsersDao _usersDao;
    private readonly IUsersRepo _usersRepo;

    public UsersExportDataHandler(IUsersDao usersDao, IUsersRepo usersRepo)
    {
        _usersDao = usersDao;
        _usersRepo = usersRepo;
    }

    public async Task<List<ExportData<UsersDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<UsersDto>> users = await _usersDao.GetAllUsers(_query);
        ProcessUsers(users);
        return users;
    }

    public async Task<List<ExportData<UsersDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        string _query = eventListener.EventListenerConfig.Data + $" OFFSET 0 ROWS FETCH NEXT {eventListener.BatchSize} ROWS ONLY";
        List<ExportData<UsersDto>> users = await _usersDao.GetAllUsers(_query);
        ProcessUsers(users);
        return users;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<UsersDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<UsersDto>> data)
    {
        var UsersDto = data.Select(x => { return x.Data; }).ToList();
        List<UsersDto> _UsersDto = await _usersRepo.UpdateUsersAsync(UsersDto);
        return true;
    }

    private static string HashPassword(string password)
    {
        if (!string.IsNullOrEmpty(password))
        {
            using (var md5Hash = MD5.Create())
            {
                byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                return "{md5}" + Convert.ToBase64String(data);
            } 
        }
        return string.Empty;
    }

    private void ProcessUsers(List<ExportData<UsersDto>> users)
    {
        foreach (var user in users)
        {
          user.Data.UserPassword = HashPassword(user.Data.UserPassword);
          user.Data.ApprovalAuthorityIndicator = user.Data.SupervisorFlag == 1 ? true : false;
        }
    }
}