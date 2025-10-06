using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using corr.integration.ctidb.model;
using Microsoft.EntityFrameworkCore;
using corr.integration.common.exception;
using corr.integration.infrastructure.helpers;
using Microsoft.Extensions.Logging;

namespace corr.integration.infrastructure.ctidbrepo;

public class MachineIdleRepo : IMachineIdleRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly ITransactRepo _transactRepo;
    private readonly ILockTableRepo _lockTableRepo;
    private readonly ILineUpChangesRepo _lineUpChangesRepo;
    private readonly IOperationWasteRepo _operationWasteRepo;    
    private readonly IMapper _mapper;
    private readonly ILogger<MachineIdleRepo> _logger;
    public MachineIdleRepo(CorrDataDbContext ctiDbContext, IMapper mapper, ITransactRepo transactRepo,
    ILockTableRepo lockTableRepo, ILineUpChangesRepo LineUpChangesRepo, IOperationWasteRepo operationWasteRepo, ILogger<MachineIdleRepo> logger)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
        _transactRepo = transactRepo;
        _lockTableRepo = lockTableRepo;
        _lineUpChangesRepo = LineUpChangesRepo;
        _operationWasteRepo = operationWasteRepo;
        _logger = logger;
    }

    public async Task<List<MachineTransactionDto>> HandleMachineIdleCommand(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation)
    {
        _logger.LogInformation($"Start Processing Machine Transaction with summary ID : {_MachineTransactionDto.MachineSummaryId} as Machine Idle event");
        await ValidateIdleMachine(_MachineTransactionDto, machine, operation);      

        var reason = await GetStopReason(_MachineTransactionDto.StopReasonLinkCombination, true);
        var existingIdleEvent = await GetOperationDownTime(_MachineTransactionDto, operation);

        if (existingIdleEvent == null)
        {
            var currentJob = _ctiDbContext.Operations.FirstOrDefault(op => op.OPMachineLink == machine.Arealink && op.OPState == DBConstants.LUISTATE_CURRENT);
            if (currentJob != null)
            {
                if ((currentJob.OPState == DBConstants.LUISTATE_CURRENT) && (currentJob.OPStatus == DBConstants.LUSTATUS_SETUP))
                {
                    currentJob.OPState = DBConstants.LUISTATE_COMMITTED;
                    currentJob.OPStatus = DBConstants.LUSTATUS_WAITING;
                    _logger.LogInformation($"Changing the current running operation : {currentJob.OperationLink} to Waiting state....");                    
                }
            }
            machine.MachineStatus = (short)MachineStatus.Idle;
            _logger.LogInformation($"Changing machine id: {machine.MachineID} status to idle....");
            var machineLink = machine != null ? machine.Arealink : -1;
            var downtime = await CreateDownTime(_MachineTransactionDto.MachineSummaryId.ToString(), _MachineTransactionDto.ShiftId, _MachineTransactionDto.StartDateTime, _MachineTransactionDto.EndDateTime, reason.StopReasonLink, new Operation()
            {
                OperationLink = -1,
                OPMachineLink = machineLink
            }); 
            _logger.LogInformation($"Creating downtime for machine summaryID : {_MachineTransactionDto.MachineSummaryId} with reason link : {reason.StopReasonLink}, reason code : {reason.StopReasonCode}");              
            await _transactRepo.ChangeMachineStatus(TransactionConstant.TRX_ChangeMachineStatus, machine.Arealink, MachineStatus.Idle, 0);
            await _transactRepo.NewMachineStatusAvailable(TransactionConstant.TRX_NewMachineStatusAvailable, machine.Arealink, MachineStatus.Idle);
        }
        else
        {
            existingIdleEvent.StopReasonLink = reason.StopReasonLink;
            _logger.LogInformation($"Updating downtime for machine summaryID : {_MachineTransactionDto.MachineSummaryId} with reason link : {reason.StopReasonLink}, reason code : {reason.StopReasonCode}");   
            await _transactRepo.ObjectAddedModified(TransactionConstant.TRX_ObjectModified, existingIdleEvent.StopPeriodLink, DBConstants.OBJ_MACHDOWN);
        }

        if (!_MachineTransactionDto.IsCommandInProcess)
        {
            var openDownTime = _ctiDbContext.MachineDown.Where(md => md.DataStr2302 == _MachineTransactionDto.MachineSummaryId.ToString()).Select(md => md).ToList();
            openDownTime.ForEach(odm =>
            {
                odm.PeriodStartDateTime = _MachineTransactionDto.StartDateTime;
                odm.PeriodEndDateTime = _MachineTransactionDto.EndDateTime;
            });
            _logger.LogInformation($"Ending all downtimes for machine summaryID : {_MachineTransactionDto.MachineSummaryId}");              
        }
        _logger.LogInformation($"End Processing Machine Transaction with summary ID : {_MachineTransactionDto.MachineSummaryId} as Machine Idle event");
        return new List<MachineTransactionDto> { _MachineTransactionDto };
    }

    public async Task ValidateIdleMachine(MachineTransactionDto machineTransactionDto, Machine machine, Operation operation)
    {
        if ((machineTransactionDto.MachineID == "") || (machineTransactionDto.MachineID == null))
        {
            throw new CorrIntgBizException($"MachineID {machineTransactionDto.MachineID} is empty or null");
        }                 
    }        

    public async Task<MachDown> CreateDownTime(string externalStopPeriodLink, string shiftId, DateTime startDateTime, DateTime endDateTime, int stopReasonLink, Operation operation)
    {
        var lastDownTimeLink = await MachineTransactionHelper.GetGeneratedIdAsync("MACHDOWN_GEN", _ctiDbContext);
        var newDownTime =
            endDateTime == startDateTime ? 
            
            new MachDown()
            {
                StopPeriodLink = lastDownTimeLink,
                StopReasonLink = stopReasonLink,
                ShiftID = shiftId, 
                ScheduledDown = 0, 
                PeriodStartDateTime = startDateTime,
                LastEditDateTime = DateTime.Now,
                AreaLink = operation.OPMachineLink,
                ParentOpLink = operation.OperationLink,
                DataStr2302 = externalStopPeriodLink
            } :  
            new MachDown()
            {
                StopPeriodLink = lastDownTimeLink,
                StopReasonLink = stopReasonLink,
                ShiftID = shiftId, 
                ScheduledDown = 0, 
                PeriodStartDateTime = startDateTime,
                PeriodEndDateTime = endDateTime,
                LastEditDateTime = DateTime.Now,
                AreaLink = operation.OPMachineLink,
                ParentOpLink = operation.OperationLink,
                DataStr2302 = externalStopPeriodLink
            };
        await _ctiDbContext.MachineDown.AddAsync(newDownTime);
        return newDownTime;
    }

    public async Task<StopReas> GetStopReason(string lookupReason, bool isIdle)
    {
        var OpCode = isIdle ? lookupReason.StartsWith("I") ? lookupReason.Substring(1).Trim() : "" 
                            : lookupReason.StartsWith("S") ? lookupReason.Substring(1).Trim() : "";
        var reason = await _ctiDbContext.StopReas.FirstOrDefaultAsync(s => s.StopReasonLink.ToString() == OpCode);
        return (reason == null) ? await _ctiDbContext.StopReas.FirstOrDefaultAsync() : reason;
    }

    public async Task<MachDown> GetOperationDownTime(MachineTransactionDto _MachineTransactionDto, Operation operation)
    {
        return await _ctiDbContext.MachineDown
        .Where(md => md.DataStr2302 == _MachineTransactionDto.MachineSummaryId.ToString()).OrderBy(md => md.StopPeriodLink)
        .FirstOrDefaultAsync();
    }

    public async Task CloseAllOperationDowntime(string machineSummaryId, DateTime endDate)
    {
        var openDownTime = await _ctiDbContext.MachineDown.Where(md =>  md.DataStr2302 == machineSummaryId).Select(md => md).ToListAsync();

        openDownTime.ForEach(odm =>
        {
            odm.PeriodEndDateTime = endDate;
        });
    }   
}