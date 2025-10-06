using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using corr.integration.ctidb.model;
using Microsoft.EntityFrameworkCore;
using corr.integration.common.exception;
using corr.integration.infrastructure.helpers;
using Microsoft.Extensions.Logging;

namespace corr.integration.infrastructure.ctidbrepo;

public class MachineDowntimeRepo : IMachineDowntimeRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly ITransactRepo _transactRepo;
    private readonly ILockTableRepo _lockTableRepo;
    private readonly ILineUpChangesRepo _lineUpChangesRepo;
    private readonly IOperationWasteRepo _operationWasteRepo;    
    private readonly IOperationRepo _operationRepo;
    private readonly IConvertingMachinePerformanceRepo _convertingMachinePerformanceRepo;    
    private readonly IMapper _mapper;
    private readonly ILogger<MachineDowntimeRepo> _logger;
    public MachineDowntimeRepo(CorrDataDbContext ctiDbContext, IMapper mapper, ITransactRepo transactRepo,
    ILockTableRepo lockTableRepo, ILineUpChangesRepo ScheduleChangesRepo, IOperationWasteRepo operationWasteRepo,
    IOperationRepo operationRepo, IConvertingMachinePerformanceRepo convertingMachinePerformanceRepo, ILogger<MachineDowntimeRepo> logger)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
        _transactRepo = transactRepo;
        _lockTableRepo = lockTableRepo;
        _lineUpChangesRepo = ScheduleChangesRepo;
        _operationWasteRepo = operationWasteRepo;
        _operationRepo = operationRepo;
        _convertingMachinePerformanceRepo = convertingMachinePerformanceRepo;
        _logger = logger;
    }

    public async Task<List<MachineTransactionDto>> HandleMachineDownTimeCommand(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation)
    {
        _logger.LogInformation($"Start Processing Machine Transaction with summary ID : {_MachineTransactionDto.MachineSummaryId} as Machine Downtime event");
        await ValidateMachineDownTime(_MachineTransactionDto, machine, operation);

        var reason = await GetStopReason(_MachineTransactionDto.StopReasonLinkCombination);
        var operationDownTimeExist = await GetOperationDowntime(_MachineTransactionDto, operation);
        if (operationDownTimeExist == null)
        {
            var downtime = await CreateDownTime(_MachineTransactionDto.MachineSummaryId.ToString(), _MachineTransactionDto.ShiftId, _MachineTransactionDto.StartDateTime, reason.StopReasonLink, operation);
            machine.MachineStatus = (short)MachineStatus.Down;
            _logger.LogInformation($"Creating downtime for machine summaryID : {_MachineTransactionDto.MachineSummaryId} with reason link : {reason.StopReasonLink}, reason code : {reason.StopReasonCode}");
            await _transactRepo.ObjectAddedModified(TransactionConstant.TRX_ObjectAdded, downtime.StopPeriodLink, DBConstants.OBJ_MACHDOWN);
            await _transactRepo.ChangeMachineStatus(TransactionConstant.TRX_ChangeMachineStatus, operation.OPMachineLink, MachineStatus.Down, 0);
            await _transactRepo.NewMachineStatusAvailable(TransactionConstant.TRX_NewMachineStatusAvailable, operation, MachineStatus.Down);

            if (_MachineTransactionDto.IsWasteAvailableInRequest)
            {
                var iWasteType = (_MachineTransactionDto.DmiCategory == (int)AutoCountDmiCategory.Setup || _MachineTransactionDto.DmiCategory == (int)AutoCountDmiCategory.MakeReady2) ? (short)WasteType.Setup : (short)WasteType.Run;
                await MachineTransactionHelper.CreateWaste(_MachineTransactionDto, iWasteType, operation, _operationWasteRepo, _logger);
            }
        }
        else
        {
            operationDownTimeExist.StopReasonLink = reason.StopReasonLink;
            _logger.LogInformation($"Updating downtime for machine summaryID : {_MachineTransactionDto.MachineSummaryId} with reason link : {reason.StopReasonLink}, reason code : {reason.StopReasonCode}");
            await _transactRepo.ObjectAddedModified(TransactionConstant.TRX_ObjectModified, operationDownTimeExist.StopPeriodLink, DBConstants.OBJ_MACHDOWN);
        }

        if (!_MachineTransactionDto.IsCommandInProcess)
        {
            if (_MachineTransactionDto.IsStopRegular)
            {
                await HandleJobDowntimeStopRegularCommand(_MachineTransactionDto, machine, operation);
            }
            if (_MachineTransactionDto.IsStopCompletedWhenMachineDown)
            {
                await HandleJobDowntimeStopCompletedCommand(_MachineTransactionDto, machine, operation);
            }
            if (_MachineTransactionDto.IsStopFrozen)
            {
                await MachineTransactionHelper.CloseAllOperationDowntime(_MachineTransactionDto.MachineSummaryId.ToString(), _MachineTransactionDto, _ctiDbContext, _logger);
                if (MachineTransactionHelper.GetOperationState(operation) == OperationState.Run)
                {
                    await MachineTransactionHelper.ProcessJobCompletedCommand(_MachineTransactionDto, machine, operation, _operationWasteRepo, _transactRepo, _ctiDbContext, _logger);
                }
                if (MachineTransactionHelper.GetOperationState(operation) == OperationState.Setup)
                {
                    await MachineTransactionHelper.ProcessJobCompletedWhenJobIsInSetup(_MachineTransactionDto, machine, operation, _operationWasteRepo, _transactRepo, _ctiDbContext, _logger);
                }
                var lastOperaton = await MachineTransactionHelper.CheckAndSplitIfJobRunOverMultipleShifts(_MachineTransactionDto, machine, operation, _ctiDbContext, _logger);
                await MachineTransactionHelper.MachineStopFrozenHandler(_MachineTransactionDto, machine, lastOperaton, _operationWasteRepo, _transactRepo, _operationRepo, _lineUpChangesRepo, _ctiDbContext, _logger);

            }
            if (_MachineTransactionDto.IsMachineEndShiftCommand)
            {
                await MachineTransactionHelper.CloseAllOperationDowntime(_MachineTransactionDto.MachineSummaryId.ToString(), _MachineTransactionDto, _ctiDbContext, _logger);
                await MachineTransactionHelper.HandleMachineEndShiftCommand(_MachineTransactionDto, machine, operation, _operationWasteRepo, _convertingMachinePerformanceRepo, _ctiDbContext, _logger);
            }             
        }

        return new List<MachineTransactionDto> { _MachineTransactionDto };
    }

    public async Task ValidateMachineDownTime(MachineTransactionDto machineTransactionDto, Machine machine, Operation operation)
    {
        if (!IsCurrentJob(operation))
        {
            //throw new CorrIntgBizException($"Job {operation.OperationLink} is not a current job !!!");
        }

        if (machineTransactionDto.MachineSummaryId == 0)
        {
            throw new CorrIntgBizException($"MachineSummaryId {machineTransactionDto.MachineSummaryId} is invalid");
        }

        if ((String.IsNullOrEmpty(machineTransactionDto.StopReasonLinkCombination) || (!machineTransactionDto.StopReasonLinkCombination.Contains("S"))))
        {
            throw new CorrIntgBizException($"StopReasonLink is empty or null or invalid format");
        }                 
    }        

    public async Task<StopReas> GetStopReason(string lookupReason)
    {
        var OpCode = lookupReason.StartsWith("S") ? lookupReason.Substring(1).Trim() : "";
        var reason = await _ctiDbContext.StopReas.FirstOrDefaultAsync(s => s.StopReasonLink.ToString() == OpCode);
        return (reason == null) ? await _ctiDbContext.StopReas.FirstOrDefaultAsync() : reason;
    }

    public async Task<MachDown> GetOperationDowntime(MachineTransactionDto _MachineTransactionDto, Operation operation)
    {
        return await _ctiDbContext.MachineDown
        .Where(md => md.ParentOpLink == operation.OperationLink && md.DataStr2302 == _MachineTransactionDto.MachineSummaryId.ToString()).OrderBy(md => md.StopPeriodLink)
        .FirstOrDefaultAsync();
    }

    public async Task<MachDown> CreateDownTime(string externalStopPeriodLink, string shiftId, DateTime startDateTime, int stopReasonLink, Operation operation)
    {
        var lastDownTimeLink = await MachineTransactionHelper.GetGeneratedIdAsync("MACHDOWN_GEN", _ctiDbContext);
        var newDownTime = new MachDown()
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
        };
        await _ctiDbContext.MachineDown.AddAsync(newDownTime);
        return newDownTime;
    }

    public async Task HandleJobDowntimeStopRegularCommand(MachineTransactionDto machineTransactionDto, Machine machine, Operation operation)
    {
        await MachineTransactionHelper.CloseAllOperationDowntime(machineTransactionDto.MachineSummaryId.ToString(), machineTransactionDto, _ctiDbContext, _logger);
        if (machineTransactionDto.IsWasteAvailableInRequest)
        {
            if (MachineTransactionHelper.GetOperationState(operation) == OperationState.Setup)
                await MachineTransactionHelper.CreateWaste(machineTransactionDto, (short)WasteType.Setup, operation, _operationWasteRepo, _logger);
            else if (MachineTransactionHelper.GetOperationState(operation) == OperationState.Run)
                await MachineTransactionHelper.CreateWaste(machineTransactionDto, (short)WasteType.Run, operation, _operationWasteRepo, _logger);    
        }        
                   
    }  

   public async Task HandleJobDowntimeStopCompletedCommand(MachineTransactionDto machineTransactionDto, Machine machine, Operation operation)
    {
        await MachineTransactionHelper.CloseAllOperationDowntime(machineTransactionDto.MachineSummaryId.ToString(), machineTransactionDto, _ctiDbContext, _logger);

        if (MachineTransactionHelper.GetOperationState(operation) == OperationState.Run)
        {
            await MachineTransactionHelper.ProcessJobCompletedCommand(machineTransactionDto, machine, operation, _operationWasteRepo, _transactRepo, _ctiDbContext, _logger);
        }
            
        if (MachineTransactionHelper.GetOperationState(operation) == OperationState.Setup)
        {
            await MachineTransactionHelper.ProcessJobCompletedWhenJobIsInSetup(machineTransactionDto, machine, operation, _operationWasteRepo, _transactRepo, _ctiDbContext, _logger);
        }                
    }     

    public bool IsCurrentJob(Operation operation) => operation.OPState == DBConstants.LUISTATE_CURRENT;
   
}