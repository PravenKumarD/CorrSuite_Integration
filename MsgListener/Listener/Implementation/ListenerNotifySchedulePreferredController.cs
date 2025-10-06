using corr.integration.common.model;
using corr.integration.core.intgrepo;
using corr.integration.domain;
using corr.integration.core.handler;
using corr.integration.msglistener.handler;
using EFI.COM.OAGIS.V4;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using corr.integration.common;
using corr.integration.intg.handler;
using Microsoft.AspNetCore.Mvc;
using static corr.integration.msglistener.listener.BODExtension;

namespace corr.integration.msglistener.listener.impl;

public class ListenerNotifySchedulePreferredController : ListenerController<NotifyScheduleDto, NotifyScheduleDto>, IListenerNotifySchedulePreferredController
{
    private readonly IEventAuditHandler _eventAuditHandler;
    private readonly ILogger<ListenerController<NotifyScheduleDto, NotifyScheduleDto>> _logger;
    private string EVENT_NAME = "NotifySchedulePreferred";
    private string ENTITY_NAME = "NotifySchedulePreferred";
    IServiceScopeFactory _serviceScopeFactory;

    public ListenerNotifySchedulePreferredController(IEventAuditHandler eventAuditHandler, ILogger<ListenerController<NotifyScheduleDto, NotifyScheduleDto>> logger, IServiceScopeFactory serviceScopeFactory)
        : base(eventAuditHandler, logger)
    {
        _eventAuditHandler = eventAuditHandler;
        _logger = logger;
        _serviceScopeFactory = serviceScopeFactory;
    }

    protected override BusinessObjectDocumentTypeEFI DeserializeBOD(string pPayload)
    {
        return Deserialize<NotifySchedulePreferredEFI>(pPayload);
    }

    protected override string GetEntityName()
    {
        return ENTITY_NAME;
    }
    protected override string GetEventName()
    {
        return EVENT_NAME;
    }

    protected override async Task<BODResponse<List<NotifyScheduleDto>>> TransformBODObject(BusinessObjectDocumentTypeEFI pBaseBODObj, EFlowMessage _eFlowMessage)
    {        
        // Process the BOD object & Transform it to Dto Objects
        List<NotifyScheduleDto> _NotifySchedules = TransformBODtoDtoObject(pBaseBODObj);

        using (IServiceScope scope = _serviceScopeFactory.CreateScope())
        {
            IScheduleHandler _ScheduleHandler = scope.ServiceProvider.GetRequiredService<IScheduleHandler>();
            Task<Func<List<NotifyScheduleDto>, Task<BODResponse<List<NotifyScheduleDto>>>>> wrappedMethod =
                    Task.FromResult(new Func<List<NotifyScheduleDto>, Task<BODResponse<List<NotifyScheduleDto>>>>(async (m) =>
                    {
                        var result = await _ScheduleHandler.NotifySchedulePreferredAsync(_NotifySchedules);
                        result.BODResponseModel = pBaseBODObj;
                        return result;
                    }
                    ));
            return await ExecuteWrappedMethod(wrappedMethod, _NotifySchedules, _eFlowMessage);
        }
    }

    internal List<NotifyScheduleDto>  TransformBODtoDtoObject(BusinessObjectDocumentTypeEFI pBaseBODObj)
    {
        NotifySchedulePreferredEFI objNotifySchedulePreferred = (pBaseBODObj as NotifySchedulePreferredEFI)!;
        List<NotifyScheduleDto> result = new List<NotifyScheduleDto>();
        foreach (ScheduleTypeEFI ScheduleObj in objNotifySchedulePreferred.DataArea.Schedule)
        {
            ScheduleTypeExtensionTypeEFI _extensionobj = ScheduleObj.Extension.FirstOrDefault(IsAssigned)?? new ScheduleTypeExtensionTypeEFI();
            NotifyScheduleDto _NotifySchedule = new NotifyScheduleDto();
            string sFormID = GetID(_extensionobj.IDSet, GetSenderID(pBaseBODObj), IDSetEnumerationTypeEFI.Form);
            string[] sOrderLink = sFormID.Split('-');
            _NotifySchedule.OrderLink = Int32.Parse(((sOrderLink.Count() > 0) ? sOrderLink[0] : "0"));
            result.Add(_NotifySchedule);
        }
        return result;
    }
}