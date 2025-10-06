using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using corr.integration.ctidb.model;
using Microsoft.EntityFrameworkCore;
using corr.integration.infrastructure.helpers;
using Microsoft.Extensions.Logging;

namespace corr.integration.infrastructure.ctidbrepo;

public class MachineSetupRepo : IMachineSetupRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly ITransactRepo _transactRepo;
    private readonly ILockTableRepo _lockTableRepo;
    private readonly ILineUpChangesRepo _lineUpChangesRepo;
    private readonly IOperationWasteRepo _operationWasteRepo;
    private readonly IOperationRepo _operationRepo;
    private readonly IConvertingMachinePerformanceRepo _convertingMachinePerformanceRepo;
    private readonly IMapper _mapper;
    private readonly ILogger<MachineSetupRepo> _logger;
    public MachineSetupRepo(CorrDataDbContext ctiDbContext, IMapper mapper, ITransactRepo transactRepo,
    ILockTableRepo lockTableRepo, ILineUpChangesRepo lineUpChangesRepo, IOperationWasteRepo operationWasteRepo, IOperationRepo operationRepo,
    IConvertingMachinePerformanceRepo convertingMachinePerformanceRepo, ILogger<MachineSetupRepo> logger)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
        _transactRepo = transactRepo;
        _lockTableRepo = lockTableRepo;
        _lineUpChangesRepo = lineUpChangesRepo;
        _operationWasteRepo = operationWasteRepo;
        _operationRepo = operationRepo;
        _convertingMachinePerformanceRepo = convertingMachinePerformanceRepo;
        _logger = logger;
    }

    public async Task<List<MachineTransactionDto>> HandleJobSetupCommand(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation)
    {
        _logger.LogInformation($"Start Processing Machine Transaction with summary ID : {_MachineTransactionDto.MachineSummaryId} as Job Setup event");
        // Lock the Lineup
        await _lockTableRepo.LockUnlockTableAsync(machine?.Arealink ?? 0, LockType.Lock);

        _MachineTransactionDto.IsSwappedJob = await IsSwappedJobAsync(_MachineTransactionDto.HasSwapEvent, machine, _MachineTransactionDto).ConfigureAwait(false);

        operation.DataStr2315 = _MachineTransactionDto.MachineSummaryId.ToString();
        
        if (_MachineTransactionDto.IsCommandInProcess || _MachineTransactionDto.IsSwappedJob)
        {
            operation.OPState = DBConstants.LUISTATE_CURRENT;
            operation.OPStatus = DBConstants.LUSTATUS_SETUP;
            operation.OPSetupStartDateTime = operation.OPSetupStartDateTime == null
                                             ? _MachineTransactionDto.StartDateTime
                                             : operation.OPSetupStartDateTime.GetValueOrDefault() > _MachineTransactionDto.StartDateTime ? _MachineTransactionDto.StartDateTime : operation.OPSetupStartDateTime;
            operation.FPiecesGoodout = (int)_MachineTransactionDto.NetCount;
            operation.FPiecesCountedin = (int)_MachineTransactionDto.GrossCount;
            operation.FPiecesWasteout = operation.FPiecesCountedin - operation.FPiecesGoodout;
            machine.MachineStatus = (short)MachineStatus.Setup;
            _logger.LogInformation($"Updating Task : {_MachineTransactionDto.TaskId} to Setup with Starttime : {operation.OPSetupStartDateTime} on Machine id: {machine.MachineID}");
            // Move the job to the top lineup
            var resequenceJobs = await _lineUpChangesRepo.MoveJobToTopLineup(machine, operation);

            // Post the transaction
            await PostTransaction(_MachineTransactionDto, operation, MachineStatus.Setup, Convert.ToInt32(_MachineTransactionDto.Speed));
        }
        else
        {
            if (_MachineTransactionDto.IsStopRegular)
            {
                await ProcessJobEndSetupRegularCommand(_MachineTransactionDto, machine, operation);
            }
            if (_MachineTransactionDto.IsStopCompletedWhenJobInSetup)
            {
                await MachineTransactionHelper.ProcessJobCompletedWhenJobIsInSetup(_MachineTransactionDto, machine, operation, _operationWasteRepo, _transactRepo, _ctiDbContext, _logger);
            }
            if (_MachineTransactionDto.IsStopFrozen)
            {
                await MachineTransactionHelper.CloseAllOperationDowntime(_MachineTransactionDto.MachineSummaryId.ToString(), _MachineTransactionDto, _ctiDbContext, _logger);
                await MachineTransactionHelper.ProcessJobCompletedWhenJobIsInSetup(_MachineTransactionDto, machine, operation, _operationWasteRepo, _transactRepo, _ctiDbContext, _logger);
                var lastOperaton = await MachineTransactionHelper.CheckAndSplitIfJobRunOverMultipleShifts(_MachineTransactionDto, machine, operation, _ctiDbContext, _logger);
                await MachineTransactionHelper.MachineStopFrozenHandler(_MachineTransactionDto, machine, lastOperaton, _operationWasteRepo, _transactRepo, _operationRepo, _lineUpChangesRepo, _ctiDbContext, _logger);
            }
            if (_MachineTransactionDto.IsMachineEndShiftCommand)
            {
                await MachineTransactionHelper.HandleMachineEndShiftCommand(_MachineTransactionDto, machine, operation, _operationWasteRepo, _convertingMachinePerformanceRepo, _ctiDbContext, _logger);
            }
            if ((_MachineTransactionDto.IsStopRegular || _MachineTransactionDto.IsStopCompletedWhenJobInSetup) &&
                (_MachineTransactionDto.MachineEvents.Any(mEvent => mEvent.eventCode == MachineConstant.EndOfRun || mEvent.eventCode == MachineConstant.TaskComplete)))
            {
                await MachineTransactionHelper.CheckAndSplitIfJobRunOverMultipleShifts(_MachineTransactionDto, machine, operation, _ctiDbContext, _logger);
            }
        }

        // Unlock the Lineup
        await _lockTableRepo.LockUnlockTableAsync(machine?.Arealink ?? 0, LockType.Unlock);
        _logger.LogInformation($"End Processing Machine Transaction with summary ID : {_MachineTransactionDto.MachineSummaryId} as Job Setup event");
        return new List<MachineTransactionDto> { _MachineTransactionDto };
    }

    private async Task ProcessJobEndSetupRegularCommand(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation)
    {
        if (_MachineTransactionDto.IsWasteAvailableInRequest)
        {
            await MachineTransactionHelper.CreateWaste(_MachineTransactionDto, (short)WasteType.Setup, operation, _operationWasteRepo, _logger);
        }
        operation.OPState = DBConstants.LUISTATE_CURRENT;
        operation.OPStatus = DBConstants.LUSTATUS_SETUP;
        operation.OPSetupStopDateTime = operation.OPSetupStopDateTime == null
                                        ? _MachineTransactionDto.EndDateTime
                                        : operation.OPSetupStopDateTime.GetValueOrDefault() > _MachineTransactionDto.EndDateTime ? operation.OPSetupStopDateTime : _MachineTransactionDto.EndDateTime;
        operation.OPSetupStopDateTime = _MachineTransactionDto.EndDateTime;
        operation.FPiecesGoodout = Convert.ToInt32(_MachineTransactionDto.NetCount);
        operation.FPiecesCountedin = Convert.ToInt32(_MachineTransactionDto.GrossCount);
        operation.FPiecesWasteout = operation.FPiecesCountedin - operation.FPiecesGoodout;
        machine.MachineStatus = (short)MachineStatus.Setup;
        _logger.LogInformation($"Updating Task : {_MachineTransactionDto.TaskId} to Setup with End DateTime : {_MachineTransactionDto.EndDateTime} on Machine id: {machine.MachineID} - StopRegular");
    }

    private async Task PostTransaction(MachineTransactionDto _MachineTransactionDto, Operation operation, int eMachineStatus, int iSpeed)
    {
        await _transactRepo.CreateTransactionRecordForConvertingStatusChange(TransactionConstant.TRX_ChangeLUStatus, operation, operation.OPStatus);
        await _transactRepo.CreateTransactionRecordForConvertingStatusChange(TransactionConstant.TRX_ChangeLUItemState, operation, operation.OPState);
        await _transactRepo.ChangeMachineStatus(TransactionConstant.TRX_ChangeMachineStatus, operation.OPMachineLink, eMachineStatus, iSpeed);
        await _transactRepo.NewMachineStatusAvailable(TransactionConstant.TRX_NewMachineStatusAvailable, operation, eMachineStatus);
    }

    private void RevertOperationAttributes(Machine machine, Operation operation)
    {
        operation.OPSetupStartDateTime = null;
        operation.OPSetupStopDateTime = null;
        operation.FPiecesGoodout = 0;
        operation.FPiecesCountedin = 0;
        operation.FPiecesWasteout = 0;
        operation.EstimatedStartDateTime = null;
        operation.EstimatedEndDateTime = null;
        operation.OPRunStartDateTime = null;
        operation.OPRunStopDateTime = null;
        operation.OPSetupStopDateTime = null;
    }

    private async Task RevertExistingSwapOperation(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation existingOperation)
    {
        RevertOperationAttributes(machine, existingOperation);

        // Reset lineup index
        var topUnscheduledLineupIndex = await _lineUpChangesRepo
            .FindLastCommitedPositionForMachine(machine, existingOperation)
            .ConfigureAwait(false);

        await _lineUpChangesRepo
            .MoveJobTo(machine, existingOperation, topUnscheduledLineupIndex)
            .ConfigureAwait(false);

        // Update operation state and status
        existingOperation.OPState = DBConstants.LUISTATE_COMMITTED;
        existingOperation.OPStatus = DBConstants.LUSTATUS_WAITING;

        // Remove waste records
        await _operationWasteRepo
            .RemoveOperationOrPreSetupWaste(existingOperation)
            .ConfigureAwait(false);

        // Remove machine downtime records
        var downtimesToRemove = await _ctiDbContext.MachineDown
            .Where(d => d.ParentOpLink == existingOperation.OperationLink)
            .ToListAsync()
            .ConfigureAwait(false);

        if (downtimesToRemove.Count > 0)
        {
            _ctiDbContext.MachineDown.RemoveRange(downtimesToRemove);
            await _ctiDbContext.SaveChangesAsync().ConfigureAwait(false);
        }
    }

    private async Task<bool> IsSwappedJobAsync(bool hasSwapEvent, Machine machine, MachineTransactionDto machineTransactionDto)
    {
        if (!hasSwapEvent)
            return false;

        var existingOperation = await _operationRepo
        .GetOperationForMachineSummaryAsync(machineTransactionDto.MachineSummaryId.ToString())
        .ConfigureAwait(false);

        if (existingOperation is null)
            return false;

        await RevertExistingSwapOperation(machineTransactionDto, machine, existingOperation)
        .ConfigureAwait(false);

        return true;
    } 
}