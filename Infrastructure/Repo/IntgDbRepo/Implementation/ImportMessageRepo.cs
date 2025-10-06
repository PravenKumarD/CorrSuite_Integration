

using System.Text.Json;
using AutoMapper;
using corr.integration.common;
using corr.integration.context;
using corr.integration.infra.model;
using corr.integration.intg.entity;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.core.intgrepo;

public class ImportMessageRepo : IImportMessageRepo
{
    private readonly IntgDbContext _context;
    private readonly IMapper _mapper;
    public ImportMessageRepo (IntgDbContext context, IMapper mapper) {
        _context = context;
        _mapper = mapper;
    }
    public async Task<ImportIntegrationMessageDto?> Get(int id)
    {
        var msg = await _context.ImportIntegrationMessage.Where(im => im.Id == id).FirstOrDefaultAsync();
        return _mapper.Map<ImportIntegrationMessageDto>(msg);
    }

    public async Task<ImportIntegrationMessageDto?> Get(string bodId, string corrId, int handlerId) {
        var msg = await _context.ImportIntegrationMessage
            .Where(im => im.BodId == bodId && im.CorrelationId == corrId && 
                im.ImportEventHandlerId == handlerId && im.Status == ImportIntegrationMessageStatus.FailedToProcess)
            .FirstOrDefaultAsync();
        return _mapper.Map<ImportIntegrationMessageDto>(msg);
    }

    public async Task<ImportIntegrationMessageDto?> GetLastProcessedItem(string topicName, int lastReadIndex)
    {
         var msg = await _context.ImportIntegrationMessage
            .Where(im => im.ImportEventHandler != null &&
            im.ImportEventHandler.ImportEventListener != null &&
            im.ImportEventHandler.ImportEventListener.TopicName != null &&
            im.ImportEventHandler.ImportEventListener.TopicName.Contains(topicName) &&
            im.Id > lastReadIndex)
            .OrderBy(im => im.Id)
            .FirstOrDefaultAsync();

        return _mapper.Map<ImportIntegrationMessageDto>(msg);

    }

    public async Task<bool> IncrementRetryCount(int msgId)
    {
        var msg = await _context.ImportIntegrationMessage.Where(im => im.Id == msgId).FirstOrDefaultAsync();
        if (msg != null) {
            msg.RetryCount ++;
            msg.MDate = DateTime.Now.ToUniversalTime();
            return await _context.SaveChangesAsync() > 0;
        } else {
            return false;
        }
    }

    public async Task<ImportIntegrationMessageDto> Save(ImportIntegrationMessageDto message)
    {
        DbImportIntegrationMessage msg = _mapper.Map<DbImportIntegrationMessage>(message);
        _context.ImportIntegrationMessage.Add(msg);
        await _context.SaveChangesAsync();
        message.Id = msg.Id;
        return message;
    }

    public async Task<bool> UpdateStatus(int msgId, ImportIntegrationMessageStatus status, IntegrationError? error = null)
    {
        string errMsg = string.Empty;
        if (error != null) {
            errMsg = error.ToString();
        }

        DbImportIntegrationMessage? message = await _context.ImportIntegrationMessage.FindAsync(msgId);
        if (message != null) {
            message.Status = status;
            message.Error = errMsg;
            message.MDate = DateTime.Now.ToUniversalTime();
        }

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateStatus(int msgId, ImportIntegrationMessageStatus status, Exception? error = null)
    {
        string errMsg = string.Empty;
        if (error != null) {
            errMsg = error.ToString();
        }

        DbImportIntegrationMessage? message = await _context.ImportIntegrationMessage.FindAsync(msgId);
        if (message != null) {
            message.Status = status;
            message.Error = errMsg;
            message.MDate = DateTime.Now.ToUniversalTime();
            if (error != null) {
                message.RetryCount += 1;
            }
        }

        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateStatus(int msgId, ImportIntegrationMessageStatus status, ImportRetValue retVal) {
        string errMsg = string.Empty;

        DbImportIntegrationMessage? message = await _context.ImportIntegrationMessage.FindAsync(msgId);
        if (message != null) {
            message.Status = status;
            message.Error = errMsg;
            if (retVal != null) {
                message.AckData = JsonSerializer.Serialize(retVal);
            }
            message.MDate = DateTime.Now.ToUniversalTime();
        }

        return await _context.SaveChangesAsync() > 0;
    }
}
