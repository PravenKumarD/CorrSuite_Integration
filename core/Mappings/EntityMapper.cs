using AutoMapper;
using datamodel.Models;
using corr.integration.domain;
using corr.integration.common.model;
using corr.integration.infra.model;
using corr.integration.common.mapping;
using corr.integration.ctidb.model;
using corr.integration.intg.entity;
using domain.DomainObjects.IntgEntity;
using System.Text.Json;

public class JsonDocumentConverter : IValueConverter<string, JsonDocument>
{
    public JsonDocument Convert(string source, ResolutionContext context)
        => JsonDocument.Parse(source);
}

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<InkColorDefTranDto, InkColorDefTran>();

        CreateMap<PaperGradeInfoDto, PaperGradeInfo>();

        CreateMap<BoardGradeDto, BoardGrade>();

        CreateMap<IntegrationMessage, DbIntegrationMessage>()
            .ForMember(dest => dest.DestinationAttributes, opt => opt.MapFrom(new DictionaryToJsonResolver<IntegrationMessage, DbIntegrationMessage>(nameof(IntegrationMessage.DestinationAttributes))));
        CreateMap<DbIntegrationMessage, IntegrationMessage>()
            .ForMember(dest => dest.DestinationAttributes, opt => opt.MapFrom(new JsonToDictionaryResolver<DbIntegrationMessage, IntegrationMessage>(nameof(IntegrationMessage.DestinationAttributes))));

        CreateMap<FluteDto, Flute>()
            .ForMember(dest => dest.IsArchieved, opt => opt.MapFrom(src => src.IsArchived == true ? 1 : 0))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted == true ? 1 : 0));

        CreateMap<Flute, FluteDto>()
            .ForMember(dest => dest.IsArchived, opt => opt.MapFrom(src => src.IsArchieved == 1))
            .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted == 1));

        // CreateMap<SupplierDto, Supplier>()
        //     .ForMember(dest => dest.IsArchived, opt => opt.MapFrom(src => src.IsArchived == true ? 1 : 0))
        //     .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted == true ? 1 : 0));

        // CreateMap<Supplier, SupplierDto>()
        //     .ForMember(dest => dest.IsArchived, opt => opt.MapFrom(src => src.IsArchived == 1))
        //     .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => src.IsDeleted == 1));

        CreateMap<NotifyScheduleDto, Order>()
            .ForMember(dest => dest.PreferredCorrugationFlag, opt => opt.MapFrom(src => src.PreferredCorrugationFlag))
            .ForMember(dest => dest.OrderLink, opt => opt.MapFrom(src => src.OrderLink))
            .ReverseMap();

        CreateMap<PlantDto, Plant>()
            .ForMember(dest => dest.Plantlink, opt => opt.MapFrom(src => src.PlantLink))
            .ForMember(dest => dest.DataInt2302, opt => opt.MapFrom(src => src.DataInt2302))
            .ReverseMap();

        CreateMap<MachineDto, Machine>()
            .ForMember(dest => dest.Arealink, opt => opt.MapFrom(src => src.AreaLink))
            .ForMember(dest => dest.MachineID, opt => opt.MapFrom(src => src.MachineID))
            .ForMember(dest => dest.DataInt2302, opt => opt.MapFrom(src => src.DataInt2302))
            .ReverseMap();

        CreateMap<UsersDto, Users>()
            .ForMember(dest => dest.UserLink, opt => opt.MapFrom(src => src.UserLink))
            .ForMember(dest => dest.DataInt2305, opt => opt.MapFrom(src => src.DataInt2305))
            .ReverseMap();

        CreateMap<StopReasDto, StopReas>()
            .ForMember(dest => dest.StopReasonLink, opt => opt.MapFrom(src => src.StopReasonLink))
            .ForMember(dest => dest.DataInt2301, opt => opt.MapFrom(src => src.DataInt2301))
            .ReverseMap();

        CreateMap<WastReasDto, WastReas>()
            .ForMember(dest => dest.WasteReasonLink, opt => opt.MapFrom(src => src.WasteReasonLink))
            .ForMember(dest => dest.DataInt2301, opt => opt.MapFrom(src => src.DataInt2301))
            .ReverseMap();

        CreateMap<OpCodeDto, Opcode>()
            .ForMember(dest => dest.OpcodeLink, opt => opt.MapFrom(src => src.OpcodeLink))
            .ForMember(dest => dest.DataInt2301, opt => opt.MapFrom(src => src.DataInt2301))
            .ReverseMap();

        CreateMap<CustomerDto, Customer>()
            .ForMember(dest => dest.CustomerLink, opt => opt.MapFrom(src => src.CustomerLink))
            .ForMember(dest => dest.UploadedFlag, opt => opt.MapFrom(src => src.DataInt2305))
            .ReverseMap();
        CreateMap<AreaShiftDto, MachineShiftDataDto>().ReverseMap();
        CreateMap<OrdersDto, Order>().ReverseMap();
        CreateMap<OperationDto, Operation>().ReverseMap();
        CreateMap<LoadTagDto, LoadTag_Data>().ReverseMap();
        CreateMap<LoadTagStationDto, LoadTag_Station>().ReverseMap();
        CreateMap<ConvertingMachinePerformanceDto, ConvertingMachinePerformance>().ReverseMap();
        CreateMap<TransactDto, Transact>().ReverseMap();
        CreateMap<LockTableDto, LockTable>().ReverseMap();
        CreateMap<OperationWasteDto, OperWast>().ReverseMap();
        CreateMap<MachDownDto, MachDown>().ReverseMap();
        CreateMap<AreaShiftDto, Areashft>().ReverseMap();

        CreateMap<DbEventListener, EventListenerDto>()
            .ForMember(dest => dest.LastScanDelta, opts => opts.Ignore());
        CreateMap<EventListenerDto, DbEventListener>();
        CreateMap<DbEventListenerConfig, EventListenerConfigDto>();
        // .ForMember(dest => dest.OtherAttributes, opt => opt.MapFrom(src => src.OtherAttributes != null ? src.OtherAttributes.RootElement.GetRawText() : "{}"));
        CreateMap<EventListenerConfigDto, DbEventListenerConfig>();
        // .ForMember(dest => dest.OtherAttributes, opt => opt.ConvertUsing(new JsonDocumentConverter(), src => src.OtherAttributes));
        CreateMap<DbEventListenerStatus, EventListenerStatusDto>().ReverseMap();
        CreateMap<DbEventTarget, EventTargetDto>();
        // .ForMember(dest => dest.Attributes, opt => opt.MapFrom(src => src.Attributes != null ? src.Attributes.RootElement.GetRawText() : "{}"));
        CreateMap<EventTargetDto, DbEventTarget>();
        // .ForMember(dest => dest.Attributes, opt => opt.ConvertUsing(new JsonDocumentConverter(), src => src.Attributes));
        CreateMap<DbAppConfig, AppConfigDto>().ReverseMap();
        CreateMap<DbEventListenerQuery, EventListenerQueryDto>().ReverseMap();
        CreateMap<DbTopicMap, TopicMapDto>().ReverseMap();
        CreateMap<DbImportEventListener, ImportEventListenerDto>().ReverseMap();
        CreateMap<DbImportEventHandler, ImportEventHandlerDto>().ReverseMap();
        CreateMap<DbImportEventHandlerStatus, ImportEventHandlerStatusDto>().ReverseMap();
        CreateMap<DbImportIntegrationMessage, ImportIntegrationMessageDto>().ReverseMap();
        CreateMap<DbAcknoledgementMessage, AcknoledgementMessageDto>().ReverseMap();
        CreateMap<DbReloadListenerEvent, ReloadListenerEventDto>().ReverseMap();

        CreateMap<ConvertingOpInfoDto, ConvertingOpInfo>();
        CreateMap<CorrugatorOpInfoDto, CorrugatorOpInfo>();
        CreateMap<LoadFormDto, LoadFormInfo>();
        CreateMap<OperProcessInfoDto, OperProcessInfo>();
        CreateMap<OperScoreInfoDto, OperScoreInfo>();
        CreateMap<OperTearTapeInfoDto, OperTearTapeInfo>();
        CreateMap<OrderImportDto, OrdersInfo>()
                .ForMember(dest => dest.ORDERID, opt => opt.MapFrom(src => src.ORDERID))
                .ForMember(dest => dest.PARTID, opt => opt.MapFrom(src => src.PARTID))
                .ForMember(dest => dest.PLANTID, opt => opt.MapFrom(src => src.PLANTID))
                .ForMember(dest => dest.INTERNALSPECID, opt => opt.MapFrom(src => src.INTERNALSPECID));

        CreateMap<OrderImportDto, SpecsInfo>()
                .ForMember(dest => dest.PARTID, opt => opt.MapFrom(src => src.PARTID))
                .ForMember(dest => dest.PLANTID, opt => opt.MapFrom(src => src.PLANTID))
                .ForMember(dest => dest.INTERNALSPECID, opt => opt.MapFrom(src => src.INTERNALSPECID));
        CreateMap<OrderInfoDto, OrdersInfo>();
        CreateMap<OrderStatusDto, OrderStatusSet>();
        CreateMap<SpecInfoDto, SpecsInfo>();

        CreateMap<CorrugatorProd, CorrugatorProductionsDto>()
            .ForMember(dest => dest.CORRCODE, opt => opt.MapFrom(src => src.CORRCODE))
            .ForMember(dest => dest.SHIFTID, opt => opt.MapFrom(src => src.SHIFTID))
            .ForMember(dest => dest.TRANSACTIONINDEX, opt => opt.MapFrom(src => src.TRANSACTIONINDEX))
            .ForMember(dest => dest.PLANTID, opt => opt.MapFrom(src => src.PLANTID))
            .ForMember(dest => dest.TEAMID, opt => opt.MapFrom(src => src.TEAMID))
            .ForMember(dest => dest.TEAMSIZE, opt => opt.MapFrom(src => src.TEAMSIZE));


        CreateMap<CorrugatorDown, DownTimeDto>();
        CreateMap<CorrugatorWaste, WasteDto>();
        CreateMap<CorrugatorProd, SetupDto>()
            .ForMember(dest => dest.Orders, opt => opt.MapFrom(src => new List<KnifeDto>
            {
                new KnifeDto
                {
                    KNIFE = "UK",
                    ORDERID = src.UKORDERID,
                    PARTID = src.UKPARTID,
                    OPERATIONNO = src.UKOPERATIONNO,
                    BLANKWIDTH = src.UKBLANKWIDTH,
                    BLANKLENGTH = src.UKBLANKLENGTH,
                    TOTALQTY = src.UKTOTALQTY,
                    GOODQTY = src.UKGOODQTY,
                    GOODQTYAUX = src.UKGOODQTYAUX,
                    WASTEQTYAUX = src.UKWASTEQTYAUX,
                    PLANNEDQTY = src.UKPLANNEDQTY,
                    PLANNEDTOTAL = src.UKPLANNEDTOTAL,
                    NUMBERACROSS = src.UKNUMBERACROSS,
                    COMPLETEFLAG = src.UKCOMPLETEFLAG,
                    MACHINETIME = src.UKMACHINETIME,
                    OPSTEPNO = src.UKOPSTEPNO,
                    PORDERID = src.UKPORDERID,
                    POPARTID = src.UKPOPARTID,
                    LOTID = src.UKLOTID,
                    NOTIFICATIONCODE = src.UKNOTIFICATIONCODE,
                    TOTALUNITQTY = src.UKTOTALUNITQTY,
                    GOODUNITQTY = src.UKGOODUNITQTY,
                    GOODUNITQTYAUX = src.UKGOODUNITQTYAUX,
                    WASTEUNITQTYAUX = src.UKWASTEUNITQTYAUX,
                    PLANNEDUNITQTY = src.UKPLANNEDUNITQTY,
                    PLANNEDUNITTOTAL = src.UKPLANNEDUNITTOTAL,
                    LINER1WEIGHT = src.UKLINER1WEIGHT,
                    MEDIUM1WEIGHT = src.UKMEDIUM1WEIGHT,
                    LINER2WEIGHT = src.UKLINER2WEIGHT,
                    MEDIUM2WEIGHT = src.UKMEDIUM2WEIGHT,
                    LINER3WEIGHT = src.UKLINER3WEIGHT,
                    MEDIUM3WEIGHT = src.UKMEDIUM3WEIGHT,
                    LINER4WEIGHT = src.UKLINER4WEIGHT,
                    ORDERROTATEFLAG = src.UKORDERROTATEFLAG
                },
                new KnifeDto
                {
                    KNIFE = "MK",
                    ORDERID = src.MKORDERID,
                    PARTID = src.MKPARTID,
                    OPERATIONNO = src.MKOPERATIONNO,
                    BLANKWIDTH = src.MKBLANKWIDTH,
                    BLANKLENGTH = src.MKBLANKLENGTH,
                    TOTALQTY = src.MKTOTALQTY,
                    GOODQTY = src.MKGOODQTY,
                    GOODQTYAUX = src.MKGOODQTYAUX,
                    WASTEQTYAUX = src.MKWASTEQTYAUX,
                    PLANNEDQTY = src.MKPLANNEDQTY,
                    PLANNEDTOTAL = src.MKPLANNEDTOTAL,
                    NUMBERACROSS = src.MKNUMBERACROSS,
                    COMPLETEFLAG = src.MKCOMPLETEFLAG,
                    MACHINETIME = src.MKMACHINETIME,
                    OPSTEPNO = src.MKOPSTEPNO,
                    PORDERID = src.MKPORDERID,
                    POPARTID = src.MKPOPARTID,
                    LOTID = src.MKLOTID,
                    NOTIFICATIONCODE = src.MKNOTIFICATIONCODE,
                    TOTALUNITQTY = src.MKTOTALUNITQTY,
                    GOODUNITQTY = src.MKGOODUNITQTY,
                    GOODUNITQTYAUX = src.MKGOODUNITQTYAUX,
                    WASTEUNITQTYAUX = src.MKWASTEUNITQTYAUX,
                    PLANNEDUNITQTY = src.MKPLANNEDUNITQTY,
                    PLANNEDUNITTOTAL = src.MKPLANNEDUNITTOTAL,
                    LINER1WEIGHT = src.MKLINER1WEIGHT,
                    MEDIUM1WEIGHT = src.MKMEDIUM1WEIGHT,
                    LINER2WEIGHT = src.MKLINER2WEIGHT,
                    MEDIUM2WEIGHT = src.MKMEDIUM2WEIGHT,
                    LINER3WEIGHT = src.MKLINER3WEIGHT,
                    MEDIUM3WEIGHT = src.MKMEDIUM3WEIGHT,
                    LINER4WEIGHT = src.MKLINER4WEIGHT,
                    ORDERROTATEFLAG = src.MKORDERROTATEFLAG
                },
                new KnifeDto
                {
                    KNIFE = "LK",
                    ORDERID = src.LKORDERID,
                    PARTID = src.LKPARTID,
                    OPERATIONNO = src.LKOPERATIONNO,
                    BLANKWIDTH = src.LKBLANKWIDTH,
                    BLANKLENGTH = src.LKBLANKLENGTH,
                    TOTALQTY = src.LKTOTALQTY,
                    GOODQTY = src.LKGOODQTY,
                    GOODQTYAUX = src.LKGOODQTYAUX,
                    WASTEQTYAUX = src.LKWASTEQTYAUX,
                    PLANNEDQTY = src.LKPLANNEDQTY,
                    PLANNEDTOTAL = src.LKPLANNEDTOTAL,
                    NUMBERACROSS = src.LKNUMBERACROSS,
                    COMPLETEFLAG = src.LKCOMPLETEFLAG,
                    MACHINETIME = src.LKMACHINETIME,
                    OPSTEPNO = src.LKOPSTEPNO,
                    PORDERID = src.LKPORDERID,
                    POPARTID = src.LKPOPARTID,
                    LOTID = src.LKLOTID,
                    NOTIFICATIONCODE = src.LKNOTIFICATIONCODE,
                    TOTALUNITQTY = src.LKTOTALUNITQTY,
                    GOODUNITQTY = src.LKGOODUNITQTY,
                    GOODUNITQTYAUX = src.LKGOODUNITQTYAUX,
                    WASTEUNITQTYAUX = src.LKWASTEUNITQTYAUX,
                    PLANNEDUNITQTY = src.LKPLANNEDUNITQTY,
                    PLANNEDUNITTOTAL = src.LKPLANNEDUNITTOTAL,
                    LINER1WEIGHT = src.LKLINER1WEIGHT,
                    MEDIUM1WEIGHT = src.LKMEDIUM1WEIGHT,
                    LINER2WEIGHT = src.LKLINER2WEIGHT,
                    MEDIUM2WEIGHT = src.LKMEDIUM2WEIGHT,
                    LINER3WEIGHT = src.LKLINER3WEIGHT,
                    MEDIUM3WEIGHT = src.LKMEDIUM3WEIGHT,
                    LINER4WEIGHT = src.LKLINER4WEIGHT,
                    ORDERROTATEFLAG = src.LKORDERROTATEFLAG
                }
            }.ToList()));    

        CreateMap<CorrugatorSchedule, CorrScheduleSetupDto>()
        .ForMember(dest => dest.SETUPID, opt => opt.MapFrom(src => src.SETUPID))
        .ForMember(dest => dest.BOARDWIDTH, opt => opt.MapFrom(src => src.BOARDWIDTH))
        .ForMember(dest => dest.GRADEID, opt => opt.MapFrom(src => src.GRADEID))
        .ForMember(dest => dest.PLANNEDSTARTDATE, opt => opt.MapFrom(src => src.PLANNEDSTARTDATE.HasValue ? src.PLANNEDSTARTDATE.Value.ToString("yyyy-MM-ddTHH:mm:ss") : null))
        .ForMember(dest => dest.PLANNEDSTARTTIME, opt => opt.MapFrom(src => src.PLANNEDSTARTTIME))
        .ForMember(dest => dest.PLANNEDENDDATE, opt => opt.MapFrom(src => src.PLANNEDENDDATE.HasValue ? src.PLANNEDENDDATE.Value.ToString("yyyy-MM-ddTHH:mm:ss") : null))
        .ForMember(dest => dest.PLANNEDENDTIME, opt => opt.MapFrom(src => src.PLANNEDENDTIME))
        .ForMember(dest => dest.LINER1, opt => opt.MapFrom(src => src.LINER1))
        .ForMember(dest => dest.MEDIUM1, opt => opt.MapFrom(src => src.MEDIUM1))
        .ForMember(dest => dest.LINER2, opt => opt.MapFrom(src => src.LINER2))
        .ForMember(dest => dest.MEDIUM2, opt => opt.MapFrom(src => src.MEDIUM2))
        .ForMember(dest => dest.LINER3, opt => opt.MapFrom(src => src.LINER3))
        .ForMember(dest => dest.MEDIUM3, opt => opt.MapFrom(src => src.MEDIUM3))
        .ForMember(dest => dest.LINER4, opt => opt.MapFrom(src => src.LINER4))
        .ForMember(dest => dest.LINER1WIDTH, opt => opt.MapFrom(src => src.LINER1WIDTH))
        .ForMember(dest => dest.MEDIUM1WIDTH, opt => opt.MapFrom(src => src.MEDIUM1WIDTH))
        .ForMember(dest => dest.LINER2WIDTH, opt => opt.MapFrom(src => src.LINER2WIDTH))
        .ForMember(dest => dest.MEDIUM2WIDTH, opt => opt.MapFrom(src => src.MEDIUM2WIDTH))
        .ForMember(dest => dest.LINER3WIDTH, opt => opt.MapFrom(src => src.LINER3WIDTH))
        .ForMember(dest => dest.MEDIUM3WIDTH, opt => opt.MapFrom(src => src.MEDIUM3WIDTH))
        .ForMember(dest => dest.LINER4WIDTH, opt => opt.MapFrom(src => src.LINER4WIDTH))
        .ForMember(dest => dest.SETUPLINK, opt => opt.MapFrom(src => src.SETUPLINK))
        .ForMember(dest => dest.TEST, opt => opt.MapFrom(src => src.TEST))
        .ForMember(dest => dest.CTISETUPID, opt => opt.MapFrom(src => src.CTISETUPID))
        .ForMember(dest => dest.SETUPINSTRUCTIONS, opt => opt.MapFrom(src => src.SETUPINSTRUCTIONS))
        .ForMember(dest => dest.Orders, opt => opt.MapFrom(src => new List<ScheduleKnifeDto>
        {
            new ScheduleKnifeDto
            {
                KNIFE = "UK",
                ORDERID = src.UKORDERID,
                PARTID = src.UKPARTID,
                OPERATIONNO = src.UKOPERATIONNO,
                BLANKWIDTH = src.UKBLANKWIDTH,
                BLANKLENGTH = src.UKBLANKLENGTH,
                PLANNEDQTY = src.UKPLANNEDQTY,
                PLANNEDTOTAL = src.UKPLANNEDTOTAL,
                NUMBERACROSS = src.UKNUMBERACROSS,
                COMPLETEFLAG = src.UKCOMPLETEFLAG,
                OPSTEPNO = src.UKOPSTEPNO,
                NEXTWORKCENTERID = src.UKNEXTWORKCENTERID,
                NEXTWORKCENTERDESC = src.UKNEXTWORKCENTERDESC,
                PLANNEDUNITQTY = src.UKPLANNEDUNITQTY,
                PLANNEDUNITTOTAL = src.UKPLANNEDUNITTOTAL,
                ORDERINSTR = src.UKORDERINSTR
            },
            new ScheduleKnifeDto
            {
                KNIFE = "MK",
                ORDERID = src.MKORDERID,
                PARTID = src.MKPARTID,
                OPERATIONNO = src.MKOPERATIONNO,
                BLANKWIDTH = src.MKBLANKWIDTH,
                BLANKLENGTH = src.MKBLANKLENGTH,
                PLANNEDQTY = src.MKPLANNEDQTY,
                PLANNEDTOTAL = src.MKPLANNEDTOTAL,
                NUMBERACROSS = src.MKNUMBERACROSS,
                COMPLETEFLAG = src.MKCOMPLETEFLAG,
                OPSTEPNO = src.MKOPSTEPNO,
                NEXTWORKCENTERID = src.MKNEXTWORKCENTERID,
                NEXTWORKCENTERDESC = src.MKNEXTWORKCENTERDESC,
                PLANNEDUNITQTY = src.MKPLANNEDUNITQTY,
                PLANNEDUNITTOTAL = src.MKPLANNEDUNITTOTAL,
                ORDERINSTR = src.MKORDERINSTR
            },
            new ScheduleKnifeDto
            {
                KNIFE = "LK",
                ORDERID = src.LKORDERID,
                PARTID = src.LKPARTID,
                OPERATIONNO = src.LKOPERATIONNO,
                BLANKWIDTH = src.LKBLANKWIDTH,
                BLANKLENGTH = src.LKBLANKLENGTH,
                PLANNEDQTY = src.LKPLANNEDQTY,
                PLANNEDTOTAL = src.LKPLANNEDTOTAL,
                NUMBERACROSS = src.LKNUMBERACROSS,
                COMPLETEFLAG = src.LKCOMPLETEFLAG,
                OPSTEPNO = src.LKOPSTEPNNO,
                NEXTWORKCENTERID = src.LKNEXTWORKCENTERID,
                NEXTWORKCENTERDESC = src.LKNEXTWORKCENTERDESC,
                PLANNEDUNITQTY = src.LKPLANNEDUNITQTY,
                PLANNEDUNITTOTAL = src.LKPLANNEDUNITTOTAL,
                ORDERINSTR = src.LKORDERINSTR
            }
        }.ToList()));

        CreateMap<ConvertDown, ConvProdDownTimeDto>();
        CreateMap<ConvertWaste, ConvProdWasteDto>();
        CreateMap<ConvertProd, ConvProdDto>();
        CreateMap<ConvertProd, ConvertingProductionsDto>();
        CreateMap<DbAppVersion, AppVersionDto>().ReverseMap();
    }
}