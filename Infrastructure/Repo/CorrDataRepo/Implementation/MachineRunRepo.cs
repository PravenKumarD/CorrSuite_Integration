using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using corr.integration.ctidb.model;
using Microsoft.EntityFrameworkCore;
using corr.integration.infrastructure.helpers;
using Microsoft.Extensions.Logging;

namespace corr.integration.infrastructure.ctidbrepo;

public class MachineRunRepo : IMachineRunRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly ITransactRepo _transactRepo;
    private readonly ILockTableRepo _lockTableRepo;
    private readonly ILineUpChangesRepo _lineUpChangesRepo;
    private readonly IOperationWasteRepo _operationWasteRepo;
    private readonly IOperationRepo _operationRepo;
    private readonly IMapper _mapper;
    private readonly IConvertingMachinePerformanceRepo _convertingMachinePerformanceRepo;
    private readonly ILogger<MachineRunRepo> _logger;
    public MachineRunRepo(CorrDataDbContext ctiDbContext, IMapper mapper, ITransactRepo transactRepo,
    ILockTableRepo lockTableRepo, ILineUpChangesRepo lineUpChangesRepo, IOperationWasteRepo operationWasteRepo, IOperationRepo operationRepo, IConvertingMachinePerformanceRepo convertingMachinePerformanceRepo,
    ILogger<MachineRunRepo> logger)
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

    public async Task<List<MachineTransactionDto>> HandleJobRunCommand(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation)
    {
        _logger.LogInformation($"Start Processing Machine Transaction with summary ID : {_MachineTransactionDto.MachineSummaryId} as Job Run event");
        // Lock the Lineup
        await _lockTableRepo.LockUnlockTableAsync(machine?.Arealink ?? 0, LockType.Lock);


        // Update operation state and status
        if (_MachineTransactionDto.IsCommandInProcess)
        {
            if (_MachineTransactionDto.IsWasteAvailableInRequest)
            {
                await MachineTransactionHelper.CreateWaste(_MachineTransactionDto, (short)WasteType.Run, operation, _operationWasteRepo, _logger);
            }

            operation.OPState = DBConstants.LUISTATE_CURRENT;
            operation.OPStatus = DBConstants.LUSTATUS_RUNNING;
            operation.OPRunStartDateTime = operation.OPRunStartDateTime == null
                                           ? _MachineTransactionDto.StartDateTime
                                           : operation.OPRunStartDateTime.GetValueOrDefault() > _MachineTransactionDto.StartDateTime ? _MachineTransactionDto.StartDateTime : operation.OPRunStartDateTime;
            operation.OPSetupStopDateTime = operation.OPSetupStopDateTime == null
                                            ? operation.OPRunStartDateTime
                                            : operation.OPSetupStopDateTime;
            machine.MachineStatus = (short)MachineStatus.Run;
            _logger.LogInformation($"Updating Task : {_MachineTransactionDto.TaskId} to Run with Starttime : {operation.OPRunStartDateTime} on Machine id: {machine.MachineID}");
            // Move the job to the top lineup
            var resequenceJobs = await _lineUpChangesRepo.MoveJobToTopLineup(machine, operation);

            // Post the transaction
            await PostTransaction(_MachineTransactionDto, operation, MachineStatus.Run, Convert.ToInt32(_MachineTransactionDto.Speed));
        }
        else
        {
            if (_MachineTransactionDto.IsStopRegular)
            {
                await ProcessJobEndRunCommand(_MachineTransactionDto, machine, operation);
            }
            if (_MachineTransactionDto.IsStopCompleted || _MachineTransactionDto.IsStopCompletedOverrun)
            {
                await MachineTransactionHelper.ProcessJobCompletedCommand(_MachineTransactionDto, machine, operation, _operationWasteRepo, _transactRepo, _ctiDbContext, _logger);
            }
            if (_MachineTransactionDto.IsStopFrozen)
            {
                await MachineTransactionHelper.CloseAllOperationDowntime(_MachineTransactionDto.MachineSummaryId.ToString(), _MachineTransactionDto, _ctiDbContext, _logger);
                await MachineTransactionHelper.ProcessJobCompletedCommand(_MachineTransactionDto, machine, operation, _operationWasteRepo, _transactRepo, _ctiDbContext, _logger);
                var lastOperaton = await MachineTransactionHelper.CheckAndSplitIfJobRunOverMultipleShifts(_MachineTransactionDto, machine, operation, _ctiDbContext, _logger);
                await MachineTransactionHelper.MachineStopFrozenHandler(_MachineTransactionDto, machine, lastOperaton, _operationWasteRepo, _transactRepo, _operationRepo, _lineUpChangesRepo, _ctiDbContext, _logger);
            }
            if (_MachineTransactionDto.IsMachineEndShiftCommand)
            {
                await MachineTransactionHelper.HandleMachineEndShiftCommand(_MachineTransactionDto, machine, operation, _operationWasteRepo, _convertingMachinePerformanceRepo, _ctiDbContext, _logger);
            }
            if ((_MachineTransactionDto.IsStopRegular || _MachineTransactionDto.IsStopCompleted || _MachineTransactionDto.IsStopCompletedOverrun) &&
                (_MachineTransactionDto.MachineEvents.Any(mEvent => mEvent.eventCode == MachineConstant.EndOfRun || mEvent.eventCode == MachineConstant.TaskComplete)))
            {
                await MachineTransactionHelper.CheckAndSplitIfJobRunOverMultipleShifts(_MachineTransactionDto, machine, operation, _ctiDbContext, _logger);
            }
        }

        // Unlock the Lineup
        await _lockTableRepo.LockUnlockTableAsync(machine?.Arealink ?? 0, LockType.Unlock);
        _logger.LogInformation($"End Processing Machine Transaction with summary ID : {_MachineTransactionDto.MachineSummaryId} as Job Run event");
        return new List<MachineTransactionDto> { _MachineTransactionDto };
    }

    private async Task PostTransaction(MachineTransactionDto _MachineTransactionDto, Operation operation, int eMachineStatus, int iSpeed)
    {
        await _transactRepo.CreateTransactionRecordForConvertingStatusChange(TransactionConstant.TRX_ChangeLUStatus, operation, operation.OPStatus);
        await _transactRepo.CreateTransactionRecordForConvertingStatusChange(TransactionConstant.TRX_ChangeLUItemState, operation, operation.OPState);
        await _transactRepo.ChangeMachineStatus(TransactionConstant.TRX_ChangeMachineStatus, operation.OPMachineLink, eMachineStatus, iSpeed);
        await _transactRepo.NewMachineStatusAvailable(TransactionConstant.TRX_NewMachineStatusAvailable, operation, eMachineStatus);
    }



    private async Task ProcessJobEndRunCommand(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation)
    {
        if (_MachineTransactionDto.IsWasteAvailableInRequest)
        {
            await MachineTransactionHelper.CreateWaste(_MachineTransactionDto, (short)WasteType.Run, operation, _operationWasteRepo, _logger);
        }
        operation.OPState = DBConstants.LUISTATE_CURRENT;
        operation.OPStatus = DBConstants.LUSTATUS_RUNNING;

        if (_MachineTransactionDto.MachineEvents.Any(mEvent => mEvent.eventCode == MachineConstant.EndOfRun || mEvent.eventCode == MachineConstant.TaskComplete))
        {
            operation.OPRunStopDateTime = operation.OPRunStopDateTime == null
                                            ? _MachineTransactionDto.EndDateTime
                                            : operation.OPRunStopDateTime.GetValueOrDefault() > _MachineTransactionDto.EndDateTime ? operation.OPRunStopDateTime : _MachineTransactionDto.EndDateTime;
            _logger.LogInformation($"Updating Task : {_MachineTransactionDto.TaskId} to Run with End DateTime : {operation.OPRunStopDateTime} on Machine id: {machine.MachineID} - ProcessJobEndRunCommand");                                
        }

        var numberOut = (int?)(operation.NumberOut) ?? 1;
        var totalSetupWasteIn = await GetTotalSetupWaste(operation, numberOut) / numberOut;
        var grosscount = _MachineTransactionDto.GrossCount;
        var netcount = _MachineTransactionDto.NetCount;

        grosscount += totalSetupWasteIn;
        machine.MachineStatus = (short)MachineStatus.Run;
        operation.FPiecesGoodout = (int)netcount;
        operation.FPiecesCountedin = (int)grosscount;
        var totalWastes = await _ctiDbContext.OperationWaste
            .Where(ow => (ow.DataInt2301 ?? 0) > 1 && ow.OrderOpLink == operation.OperationLink)
            .SumAsync(ow => ow.WasteCount);
        operation.FPiecesWasteout = totalWastes;         
    }

    public async Task<int> GetTotalSetupWaste(Operation operation, int numberout)
    {
        var totalSetupWaste = 0;
        var setupWasteReasonLinks = await _ctiDbContext.WastReas.Where(wr => ((int?)(wr.WasteCategory) ?? (int)WasteType.UnKnow) == (int)WasteType.Setup).Select(wr => wr.WasteReasonLink).ToListAsync();
        var opSetupWaste = await _ctiDbContext.OperationWaste.Where(wr => setupWasteReasonLinks.Contains(wr.WasteReasonLink ?? (int)WasteType.UnKnow)).Select(wr => wr).ToListAsync();
        if (opSetupWaste != null)
        {
            totalSetupWaste = opSetupWaste.Sum(w => w.WasteCount);
        }
        return totalSetupWaste;
    }

   
}