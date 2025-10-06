using AutoMapper;
using corr.integration.context;
using corr.integration.infra.model;
using corr.integration.intg.entity;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.core.intgrepo;

public class AckMessageRepo : IAckMessageRepo
{
    private IntgDbContext _context;
    IMapper _mapper;
    public AckMessageRepo(IntgDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<AcknoledgementMessageDto?> Get(int id)
    {
        var msg = await _context.AcknoledgementMessages
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync();
        if (msg == null)
            return null;
        return _mapper.Map<AcknoledgementMessageDto>(msg);
    }

    public async Task<AcknoledgementMessageDto?> Get(string bodId, string corrId, int handlerId)
    {
        var msg = await _context.AcknoledgementMessages
            .Where(x => x.BodId == bodId && x.CorrelationId == corrId
                && x.Status == IntegrationMessageStatus.FailedToProcess
                && x.ImportEventHandlerId == handlerId)
            .FirstOrDefaultAsync();
        if (msg == null)        
            return null;        
        return _mapper.Map<AcknoledgementMessageDto>(msg);
    }

    public async Task<bool> IncrementRetryCount(int msgId)
    {
        var msg = await _context.AcknoledgementMessages
            .Where(x => x.Id == msgId)
            .FirstOrDefaultAsync();
        if (msg != null)
        {
            msg.RetryCount++;
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }

    public async Task<AcknoledgementMessageDto> Save(AcknoledgementMessageDto message)
    {
        var msg = _mapper.Map<DbAcknoledgementMessage>(message);
        await _context.AcknoledgementMessages.AddAsync(msg);
        await _context.SaveChangesAsync();
        return _mapper.Map<AcknoledgementMessageDto>(msg);
    }

    public async Task<bool> UpdateStatus(int msgId, IntegrationMessageStatus status)
    {
        var msg = await _context.AcknoledgementMessages
            .Where(x => x.Id == msgId)
            .FirstOrDefaultAsync();
        if (msg != null)
        {
            msg.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }

    public async Task<bool> UpdateAcknowledgementStatus(int msgId, IntegrationMessageAcknowledgeStatus status, string errorMessage)
    {
        var msg = await _context.AcknoledgementMessages
            .Where(x => x.Id == msgId)
            .FirstOrDefaultAsync();
        
        if (msg != null)
        {
            msg.AcknowledgeStatus = status;
            msg.AcknowledgeErrorMsg = errorMessage;
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }

    public async Task<bool> UpdateStatus(int msgId, IntegrationMessageStatus status, Exception? error = null)
    {
        var msg = await _context.AcknoledgementMessages
            .Where(x => x.Id == msgId)
            .FirstOrDefaultAsync();
        if (msg != null)
        {
            msg.Status = status;
            if (error != null)
            {
                msg.Error = error.Message;
            }
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }
}