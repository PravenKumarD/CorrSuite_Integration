using AutoMapper;
using corr.integration.common;
using corr.integration.common.model;
using corr.integration.context;
using corr.integration.infra.model;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.core.intgrepo;

public class IntgMessageRepo: IIntgMessageRepo
{
    IntgDbContext _context;
    IMapper _mapper;
    public IntgMessageRepo(IntgDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public async Task<IntegrationMessage> Save(IntegrationMessage message)
    {
        DbIntegrationMessage dbMessage = _mapper.Map<DbIntegrationMessage>(message);
        _context.IntegrationMessage.Add(dbMessage);
        await _context.SaveChangesAsync();
        message.Id = dbMessage.Id;
        return message;
    }

    public async Task<bool> UpdateStatus(int msgId, IntegrationMessageStatus status, Exception? error = null)
    {
        string errMsg = string.Empty;
        if (error != null) {
            errMsg = error.ToString();
        }

        DbIntegrationMessage? message = await _context.IntegrationMessage.FindAsync(msgId);
        if (message != null) {
            message.Status = status;
            message.Error = errMsg;
            message.ModifiedDate = DateTime.Now.ToUniversalTime();
        }

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateStatus(int msgId, IntegrationMessageStatus status, IntegrationError? error = null)
    {
        string errMsg = string.Empty;
        if (error != null) {
            errMsg = error.ToString();
        }

        DbIntegrationMessage? message = await _context.IntegrationMessage.FindAsync(msgId);
        if (message != null) {
            message.Status = status;
            message.Error = errMsg;
            message.ModifiedDate = DateTime.Now.ToUniversalTime();
        }

        return await _context.SaveChangesAsync() > 0;
    }
    public async Task<bool> IncrementRetryCount(int msgId)
    {
        var rowsAffected = await _context.IntegrationMessage
            .Where(m => m.Id == msgId)
            .ExecuteUpdateAsync(m => m.SetProperty(p => p.RetryCount, p => p.RetryCount + 1));

        return rowsAffected > 0;
    }


    public async Task<IntegrationMessage?> Get(int id)
    {
        DbIntegrationMessage? dbMessage = await _context.IntegrationMessage.FindAsync(id);
        if (dbMessage == null)
        {
            return null;
        }
        return _mapper.Map<IntegrationMessage>(dbMessage);
    }
}