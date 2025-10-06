using AutoMapper;
using corr.integration.common;
using corr.integration.common.model;
using corr.integration.context;
using corr.integration.core.intgrepo;
using Microsoft.Extensions.Logging;

namespace corr.integration.intg.handler;

public class IntegrationMessageHandler : IIntegrationMessageHandler
{
    private readonly ILogger<IntegrationMessageHandler> _logger;
    private readonly IMapper _mapper;
    private readonly IIntgMessageRepo _messageRepo;
    public IntegrationMessageHandler(
        IIntgMessageRepo messageRepo,
        IMapper mapper,
        ILogger<IntegrationMessageHandler> logger) {
        _mapper = mapper;
        _logger = logger;
        _messageRepo = messageRepo;
    }
    public async Task<IntegrationMessage?> Get(int id)
    {
        return await _messageRepo.Get(id);
    }

    public async Task<bool> IncrementRetryCount(int msgId)
    {
        return await _messageRepo.IncrementRetryCount(msgId);
    }

    public async Task<IntegrationMessage> Save(IntegrationMessage message)
    {
        return await _messageRepo.Save(message);
    }

    public async Task<bool> UpdateStatus(int msgId, IntegrationMessageStatus status, IntegrationError? error = null)
    {
        return await _messageRepo.UpdateStatus(msgId, status, error);
    }
    public async Task<bool> UpdateStatus(int msgId, IntegrationMessageStatus status, Exception? error = null)
    {
        return await _messageRepo.UpdateStatus(msgId, status, error);
    }
}