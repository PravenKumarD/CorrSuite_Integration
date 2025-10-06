using corr.integration.common;
using corr.integration.common.exception;
using corr.integration.common.model;
using corr.integration.core.intgrepo;
using corr.integration.msgdispatcher.handler;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;

public class MsgHandler : IMsgHandler
{
    IMessageDispatcher _messageDispatcher;
    IIntgMessageRepo _intgMessageRepo;
    ILogger<MsgHandler> _logger;
    public MsgHandler(ILogger<MsgHandler> logger,
        IMessageDispatcher messageDispatcher, IIntgMessageRepo intgMessageRepo)
    {
        _logger = logger;
        _messageDispatcher = messageDispatcher;
        _intgMessageRepo = intgMessageRepo;
    }
    public async Task HandleMessage(IntegrationMessage message)
    {
        _logger.LogInformation($"Handling message {message.Destination}");
        message.Status = IntegrationMessageStatus.Processing;
        message = await _intgMessageRepo.Save(message);
        try {
            await _messageDispatcher.DispatchMessage(message);
            await _intgMessageRepo.UpdateStatus(message.Id, IntegrationMessageStatus.SuccessfullyProcessed, null);
        } catch (IntegrationError error) {
            throw;
        }
        catch (Exception ex) {
            _logger.LogError(ex, $"Failed to handle message {message.Destination}");
            IntegrationError error = new IntegrationError(ex.Message, ErrorCode.FAILED_TO_SEND_DESTINATION);
            await _intgMessageRepo.UpdateStatus(message.Id, IntegrationMessageStatus.FailedToProcess, error);
            throw error;
        }
    }
}
