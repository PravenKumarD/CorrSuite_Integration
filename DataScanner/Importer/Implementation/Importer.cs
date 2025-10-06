using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.intg.entity;
using corr.integration.core.handler;
using corr.integration.intg.handler;
using corr.integration.domain;
using System.Text.Json;
using corr.integration.common.model;

namespace corr.integration.importhandler;

public class Importer<T> where T : IPlantEntity {
    private readonly IServiceScopeFactory _serviceScopeFactory;

    private void UpdateEventListenerStatus(ImportEventListenerDto eventListener, ImportRetValue retVal, IImportEventListenerHandler importConfigHandler)
    {
        eventListener.LastScanTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

        if (retVal.status == ImportIntegrationMessageStatus.Processed ||
            retVal.status == ImportIntegrationMessageStatus.StagedAwaitingProcessing)
        {
            eventListener.LastScanStatus = ExportStatusCodes.SUCCESS;
            eventListener.ErrorMsg = string.Empty;
        }
        else if (retVal.status == ImportIntegrationMessageStatus.FailedToProcess ||
                retVal.status == ImportIntegrationMessageStatus.PermanentlyFailed)
        {
            eventListener.LastScanStatus = ExportStatusCodes.ERROR;

            if (retVal.Extra != null && retVal.Extra.TryGetValue("ResponsePayload", out var responsePayloadJson) &&
                !string.IsNullOrWhiteSpace(responsePayloadJson))
            {
                var resp = JsonSerializer.Deserialize<ResponsePayload>(responsePayloadJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                eventListener.ErrorMsg = resp?.error?.Select(e => $"{e.field}: {e.errormessage}").FirstOrDefault() ?? "Unknown error";
            }
            else
            {
                eventListener.ErrorMsg = "Unknown error. Check logs for details.";
            }
        }
        else
        {
            eventListener.LastScanStatus = ExportStatusCodes.UNKNOWN;
        }

        importConfigHandler.UpdateEventListener(eventListener).GetAwaiter().GetResult();
    }

    public Importer(IServiceScopeFactory serviceScopeFactory)
    {
        _serviceScopeFactory = serviceScopeFactory;
    }

    public async Task<ImportRetValue> HandleEvent(ImportEventListenerDto eventListener,
        ImportEventHandlerDto handlerDto,
        eFlowMessage message,
        IImportEventHandler eventHandler,
        Type serviceType)
    {

        using (var scope = _serviceScopeFactory.CreateScope())
        {
            IImportEventListenerHandler importConfigHandler = scope.ServiceProvider.GetRequiredService<IImportEventListenerHandler>();
            IImportDataHandler<T>? handler = scope.ServiceProvider.GetService(serviceType) as IImportDataHandler<T>;
            if ((handler == null) || (importConfigHandler == null))
            {
                ResponsePayload responsePayload = CoreUtils.GetGenericResponsePayload(
                    $"Handler of type {serviceType} not found for event listener {eventListener.Name}", "");

                var response = JsonSerializer.Serialize(responsePayload, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return new ImportRetValue
                {
                    EntityName = eventListener.Name,
                    status = ImportIntegrationMessageStatus.FailedToProcess,
                    Extra = new Dictionary<string, string>
                    {
                        { "ResponsePayload", response }
                    },
                };
            }

            ImportRetValue retVal = await handler.ImportData(eventListener, handlerDto, message);

            // Update the event listener with the new values
            UpdateEventListenerStatus(eventListener, retVal, importConfigHandler);

            return retVal;
        }
    }
}