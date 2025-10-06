using corr.integration.ctidb.model;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using corr.ctidb.dbcontext;
using Microsoft.EntityFrameworkCore;
using corr.integration.common.exception;
using Microsoft.Extensions.Logging;

namespace corr.integration.infrastructure.helpers;

public static class MachineTransactionHelper
{
    public static async Task<List<OperationWasteDto>> CreateWaste(
        MachineTransactionDto _MachineTransactionDto,
        Int16 wasteType,
        Operation operation,
        IOperationWasteRepo _operationWasteRepo, ILogger logger)
    {
        var _OperationWasteDto = new List<OperationWasteDto>();
        foreach (var waste in _MachineTransactionDto.MachineWastes)
        {
            var OperationWasteDto = new OperationWasteDto()
            {
                OrderOpLink = operation.OperationLink,
                OpCode = waste.OpCodeID,
                WasteCategory = wasteType,
                WasteDateTime = waste.DateTime,
                WasteCount = waste.WasteCount,
                DataInt2301 = wasteType,
                LastEditDateTime = DateTime.Now,
                Remarks = _MachineTransactionDto.WasteComments,
                DataStr2301 = _MachineTransactionDto.MachineSummaryId.ToString(),
                DataStr2302 = waste.MachineWasteID.ToString()
            };
            _OperationWasteDto.Add(OperationWasteDto);
        }
        logger.LogInformation($"Creating {_MachineTransactionDto.MachineWastes.Count()} waste records for OperationLink - {operation.OperationLink}, WasteType: {wasteType}, with total WasteCount as : {_MachineTransactionDto.MachineWastes.Sum(w => w.WasteCount)}");
        return await _operationWasteRepo.CreateOrUpdateOperationWaste(_OperationWasteDto);
    }

    public static OperationState GetOperationState(Operation operation)
    {
        var state = OperationState.UnKnow;
        switch (operation)
        {
            case Operation op when op.OPState == DBConstants.LUISTATE_CURRENT && op.OPStatus == DBConstants.LUSTATUS_SETUP:
                state = OperationState.Setup;
                break;
            case Operation op when op.OPState == DBConstants.LUISTATE_CURRENT && op.OPStatus == DBConstants.LUSTATUS_RUNNING:
                state = OperationState.Run;
                break;
            default:
                return state;
        }
        return state;
    }

    public static async Task ProcessJobCompletedWhenJobIsInSetup(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation,
    IOperationWasteRepo _operationWasteRepo, ITransactRepo transactRepo, CorrDataDbContext _ctiDbContext, ILogger logger)
    {
        if (MachineTransactionHelper.GetOperationState(operation) == OperationState.Run)
        {
            if (_MachineTransactionDto.IsWasteAvailableInRequest)
            {
                await CreateWaste(_MachineTransactionDto, (short)WasteType.Run, operation, _operationWasteRepo, logger);
            }
            await HandleJobCompleted(_MachineTransactionDto, machine, operation, _ctiDbContext);           
            logger.LogInformation($"Updating Task : {_MachineTransactionDto.TaskId} to Setup with End DateTime : {_MachineTransactionDto.EndDateTime} on Machine id: {machine.MachineID} - HandleJobCompleted");              
        }

        if (MachineTransactionHelper.GetOperationState(operation) == OperationState.Setup)
        {
            if (_MachineTransactionDto.IsWasteAvailableInRequest)
            {
                await CreateWaste(_MachineTransactionDto, (short)WasteType.Setup, operation, _operationWasteRepo, logger);
            }

            await HandleJobCompletedSetupMode(_MachineTransactionDto, machine, operation, _ctiDbContext);
            logger.LogInformation($"Updating Task : {_MachineTransactionDto.TaskId} to Setup with End DateTime : {_MachineTransactionDto.EndDateTime} on Machine id: {machine.MachineID} - HandleJobCompletedSetupMode"); 
        }

        // Post the transaction
        await PostTransaction(_MachineTransactionDto, operation, MachineStatus.Setup, Convert.ToInt32(_MachineTransactionDto.Speed), transactRepo);
    }

    public static async Task<MachineTransactionDto> HandleJobCompleted(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation, CorrDataDbContext _ctiDbContext)
    {
        if (operation != null)
        {
            operation.OPState = (short)DBConstants.LUISTATE_ARCHIVE;
            operation.OPStatus = (short)DBConstants.LUSTATUS_COMPLETED;
            operation.OPSetupStartDateTime = operation.OPSetupStartDateTime ?? _MachineTransactionDto.StartDateTime;
            operation.OPRunStartDateTime = operation.OPRunStartDateTime ?? _MachineTransactionDto.StartDateTime;
            operation.OPSetupStopDateTime = operation.OPSetupStopDateTime ?? operation.OPRunStartDateTime;
            operation.OPRunStopDateTime = _MachineTransactionDto.EndDateTime;
            machine.MachineStatus = (short)MachineStatus.Idle;
            switch (_MachineTransactionDto)
            {
                case MachineTransactionDto mt when mt.SplitNumber == 0:
                    {
                        operation.FPiecesCountedin = _MachineTransactionDto.MSGrossCounter;
                        operation.FPiecesGoodout = _MachineTransactionDto.NetCounter;
                        operation.FPiecesWasteout = await GetTotalWaste(operation, _ctiDbContext);
                        break;
                    }
                default:
                    return _MachineTransactionDto;
            }

        }
        return _MachineTransactionDto;
    }

    public static async Task<MachineTransactionDto> HandleJobCompletedSetupMode(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation, CorrDataDbContext _ctiDbContext)
    {
        if (operation != null)
        {
            operation.OPState = (short)DBConstants.LUISTATE_ARCHIVE;
            operation.OPStatus = (short)DBConstants.LUSTATUS_COMPLETED;
            operation.OPSetupStartDateTime = operation.OPSetupStartDateTime ?? _MachineTransactionDto.StartDateTime;
            operation.OPRunStartDateTime = _MachineTransactionDto.EndDateTime;
            operation.OPSetupStopDateTime = _MachineTransactionDto.EndDateTime;
            operation.OPRunStopDateTime = _MachineTransactionDto.EndDateTime;
            machine.MachineStatus = (short)MachineStatus.Idle;
            switch (_MachineTransactionDto)
            {
                case MachineTransactionDto mt when mt.SplitNumber == 0:
                    {
                        operation.FPiecesCountedin = _MachineTransactionDto.MSGrossCounter;
                        operation.FPiecesGoodout = _MachineTransactionDto.NetCounter;
                        operation.FPiecesWasteout = await GetTotalWaste(operation, _ctiDbContext);
                        break;
                    }
                default:
                    return _MachineTransactionDto;
            }

        }
        return _MachineTransactionDto;
    }

    public static async Task<int> GetTotalWaste(Operation operation, CorrDataDbContext _ctiDbContext)
    {
        var totalWastes = await _ctiDbContext.OperationWaste.Where(ow => (ow.DataInt2301 ?? 0) > 1 && ow.OrderOpLink == operation.OperationLink).SumAsync(ow => ow.WasteCount);
        return totalWastes;
    }

    private static async Task PostTransaction(MachineTransactionDto _MachineTransactionDto, Operation operation, int eMachineStatus, int iSpeed, ITransactRepo transactRepo)
    {
        await transactRepo.CreateTransactionRecordForConvertingStatusChange(TransactionConstant.TRX_ChangeLUStatus, operation, operation.OPStatus);
        await transactRepo.CreateTransactionRecordForConvertingStatusChange(TransactionConstant.TRX_ChangeLUItemState, operation, operation.OPState);
        await transactRepo.ChangeMachineStatus(TransactionConstant.TRX_ChangeMachineStatus, operation.OPMachineLink, eMachineStatus, iSpeed);
        await transactRepo.NewMachineStatusAvailable(TransactionConstant.TRX_NewMachineStatusAvailable, operation, eMachineStatus);
    }

    public static async Task ProcessJobCompletedCommand(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation,
    IOperationWasteRepo _operationWasteRepo, ITransactRepo transactRepo, CorrDataDbContext _ctiDbContext, ILogger logger)
    {
        if (_MachineTransactionDto.IsWasteAvailableInRequest)
        {
            await MachineTransactionHelper.CreateWaste(_MachineTransactionDto, (short)WasteType.Run, operation, _operationWasteRepo, logger);
        }

        var wasteout = (_MachineTransactionDto.GrossCount * operation.NumberOut) - _MachineTransactionDto.NetCounter;
        operation.OPState = (short)DBConstants.LUISTATE_ARCHIVE;
        operation.OPStatus = (short)DBConstants.LUSTATUS_COMPLETED;
        operation.OPSetupStartDateTime = operation.OPSetupStartDateTime ?? _MachineTransactionDto.StartDateTime;
        operation.OPRunStartDateTime = operation.OPRunStartDateTime ?? _MachineTransactionDto.StartDateTime;
        operation.OPSetupStopDateTime = operation.OPSetupStopDateTime ?? operation.OPRunStartDateTime;
        operation.OPRunStopDateTime = _MachineTransactionDto.EndDateTime;

        operation.FPiecesCountedin = _MachineTransactionDto.MSGrossCounter;
        operation.FPiecesGoodout = _MachineTransactionDto.NetCounter;
        operation.FPiecesWasteout = await GetTotalWaste(operation, _ctiDbContext);

        machine.MachineStatus = (short)MachineStatus.Idle;
        logger.LogInformation($"Updating Task : {_MachineTransactionDto.TaskId} to Run with End DateTime : {operation.OPRunStopDateTime} on Machine id: {machine.MachineID} - ProcessJobCompletedCommand"); 

        // Post the transaction
        await PostTransaction(_MachineTransactionDto, operation, MachineStatus.Idle, 0, transactRepo);
        await transactRepo.MachineLineupModified(TransactionConstant.TRX_MachineLineupModified, operation.OPMachineLink, 0, 1, 0);
    }

    public static async Task CloseAllOperationDowntime(string machineSummaryId, MachineTransactionDto machineTransactionDto, CorrDataDbContext _ctiDbContext, ILogger logger)
    {
        var openDownTime = await _ctiDbContext.MachineDown.Where(md => md.DataStr2302 == machineSummaryId).Select(md => md).ToListAsync();

        openDownTime.ForEach(odm =>
        {
            odm.PeriodStartDateTime = machineTransactionDto.StartDateTime;
            odm.PeriodEndDateTime = machineTransactionDto.EndDateTime;
        });

        logger.LogInformation($"Closing all Downtimes with EndDatetime as : {machineTransactionDto.EndDateTime} for machinesummaryID : {machineSummaryId}"); 
    }

    public static async Task MachineStopFrozenHandler(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation,
    IOperationWasteRepo _operationWasteRepo, ITransactRepo transactRepo, IOperationRepo operationRepo, ILineUpChangesRepo lineUpChangesRepo, CorrDataDbContext _ctiDbContext,
    ILogger logger)
    {
        var splitOperation = await operationRepo.SplitOperationAsync(operation, machine);
        splitOperation.SuspendedJobID = null;

        var topUnscheduledLineupIndex = await lineUpChangesRepo.FindLastCommitedPositionForMachine(machine, operation);
        var resequenceJobs = await lineUpChangesRepo.MoveJobTo(machine, splitOperation, topUnscheduledLineupIndex);
        splitOperation.OPState = DBConstants.LUISTATE_COMMITTED;
        splitOperation.OPStatus = DBConstants.LUSTATUS_WAITING;
        var lastCommittedtask = await lineUpChangesRepo.FindLastCommitedTask(machine);
        UpdateEstimatedDates(splitOperation, lastCommittedtask);
        logger.LogInformation($"A New Split for Task ID : {_MachineTransactionDto.TaskId} was created with split number {splitOperation.SplitNumber} and OPLineupIndex as : {topUnscheduledLineupIndex} since the job was frozen");

        var order = await _ctiDbContext.Orders.Where(x => x.OrderLink == operation.OrderLink).FirstOrDefaultAsync();

        // Post the transaction
        await transactRepo.LineupItemSplit(TransactionConstant.TRX_LineupItemSplit, operation.OPMachineLink, operation.OperationLink, splitOperation.OperationLink, splitOperation.FPiecesplannedin.GetValueOrDefault());
        await transactRepo.LineupItemMoved(TransactionConstant.TRX_LineupItemMoved, splitOperation.OperationLink, splitOperation.OrderLink, splitOperation.OPMachineLink, splitOperation.OPLineupIndex, splitOperation.OPLineupIndex, splitOperation.OPMachineLink);
        await transactRepo.MachineLineupModified(TransactionConstant.TRX_MachineLineupModified, machine.Arealink, 1, 0, 0);
        await transactRepo.OrderModified(TransactionConstant.TRX_OrderModified, order.OrderId, order.PartId, order.PlantLink, operation.OrderLink, order.OrderSplitNumber ?? 0);
        await transactRepo.CreateTransactionRecordForConvertingStatusChange(TransactionConstant.TRX_ChangeLUStatus, splitOperation, splitOperation.OPStatus);
        await transactRepo.CreateTransactionRecordForConvertingStatusChange(TransactionConstant.TRX_ChangeLUItemState, splitOperation, splitOperation.OPState);
    }

    public static void UpdateEstimatedDates(Operation operation, Operation lastCommittedtask)
    {   
        if (lastCommittedtask?.DataDT2301 != null)
        {
            operation.DataDT2301 = lastCommittedtask.DataDT2303;
            operation.DataDT2302 = operation.DataDT2301.HasValue
                ? operation.DataDT2301.Value.AddMinutes(operation.FProjectedSetupDuration ?? 0)
                : null;
            operation.DataDT2303 = operation.DataDT2302;
            if (operation.FProjectedRunningRate > 0)
            {
                operation.DataDT2303 = operation.DataDT2302.HasValue
                    ? operation.DataDT2302.Value.AddDays(
                        operation.FProjectedRunningRate != 0
                            ? (double)(operation.FPiecesplannedin / (operation.FProjectedRunningRate / 24.0))
                            : 0)
                    : null;
            }
        }
        else
        {
            operation.EstimatedStartDateTime = lastCommittedtask?.EstimatedEndDateTime ?? 0;
            int nMinutesElapsed = operation.FProjectedSetupDuration ?? 0;
            operation.EstimatedEndDateTime = operation.EstimatedStartDateTime + nMinutesElapsed;
            if (operation.FProjectedRunningRate > 0)
            {
                nMinutesElapsed += (int)((operation?.FPiecesplannedin ?? 0 / operation.FProjectedRunningRate) * 60);
                operation.EstimatedEndDateTime = operation.EstimatedStartDateTime + nMinutesElapsed;
            }
        }
    }

    public static async Task HandleMachineEndShiftCommand(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation,
    IOperationWasteRepo _operationWasteRepo, IConvertingMachinePerformanceRepo _convertingMachinePerformanceRepo, CorrDataDbContext _ctiDbContext, ILogger logger)
    {
        if (GetOperationState(operation) == OperationState.Run)
        {
            if (_MachineTransactionDto.IsWasteAvailableInRequest)
            {
                await CreateWaste(_MachineTransactionDto, (short)WasteType.Run, operation, _operationWasteRepo, logger);
            }
        }
        if (GetOperationState(operation) == OperationState.Setup)
        {
            if (_MachineTransactionDto.IsWasteAvailableInRequest)
            {
                await CreateWaste(_MachineTransactionDto, (short)WasteType.Setup, operation, _operationWasteRepo, logger);
            }
        }
        operation.FPiecesCountedin = _MachineTransactionDto.MSGrossCounter;
        operation.FPiecesGoodout = _MachineTransactionDto.NetCounter;
        operation.FPiecesWasteout = await GetTotalWaste(operation, _ctiDbContext);
        var iShiftLink = await _ctiDbContext.AreaShift.Where(x => x.AreaLink == machine.Arealink && x.EndDateTime <= _MachineTransactionDto.MachineEndShiftDateTime)
            .OrderByDescending(x => x.EndDateTime)
            .Select(x => x.ShiftLink).FirstOrDefaultAsync();
        var rItem = new ConvertingMachinePerformanceDto
        {
            TaskID = _MachineTransactionDto.TaskId,
            JobID = _MachineTransactionDto.JobId,
            MachineID = _MachineTransactionDto.MachineID,
            PlantId = _MachineTransactionDto.PlantId,
            PiecesCountedIn = _MachineTransactionDto.MSGrossCounter,
            DataInt2301 = _MachineTransactionDto.NetCounter,
            DataInt2302 = operation.FPiecesWasteout,
            DataInt2303 = iShiftLink,
            DataInt2304 = 1, // (indicating that the data was recorded as part of a shift change)
            EventDateTime = _MachineTransactionDto.MachineEndShiftDateTime?.ToString("yyyy-MM-dd HH:mm:ss")
        };
        // Decode the task ID and assign it to recpective values.
        string[] parts = rItem.TaskID.Split(new[] { '-', '_' });
        if (parts.Length != 5)
        {
            throw new CorrIntgBizException("TaskId under MachineProgressCommand->MachineProgress->Product->taskId in the ProcessMachineProgressCommand is in invalid format. Expected format is 'OrderID-PartID_OrderSplitNumber-OperationNo_OPerationSplitNumber'.");
        }
        rItem.OrderID = parts[0];
        rItem.PartID = parts[1];
        rItem.SplitNumber = int.Parse(parts[2]);
        rItem.OperationNo = int.Parse(parts[3]);
        rItem.OPSplitNumber = int.Parse(parts[4]);
        logger.LogInformation($"ConvertingMachinePerformanceDto object created successfully for task ID : {rItem.TaskID}");
        List<ConvertingMachinePerformanceDto> _ConvertingMachinePerformanceDto = new List<ConvertingMachinePerformanceDto>() { rItem };
        List<ConvertingMachinePerformanceDto> _ConvertingMachinePerformanceDtoUpdated = await _convertingMachinePerformanceRepo.CreateOrUpdateMachineTransactTxn(_ConvertingMachinePerformanceDto);

    }


    public static async Task<int> GetGeneratedIdAsync(string generatorName, CorrDataDbContext _ctiDbContext)
    {
        int generatedId = 0;
        var connection = _ctiDbContext.Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open)
        {
            await connection.OpenAsync();
        }
        using (var command = connection.CreateCommand())
        {
            command.CommandText = "GETGENID";
            command.CommandType = System.Data.CommandType.StoredProcedure;

            var parameter = command.CreateParameter();
            parameter.ParameterName = "@GENERATOR";
            parameter.Value = generatorName;
            command.Parameters.Add(parameter);

            var outputParameter = command.CreateParameter();
            outputParameter.ParameterName = "@RESULT";
            outputParameter.DbType = System.Data.DbType.Int32;
            outputParameter.Direction = System.Data.ParameterDirection.Output;
            command.Parameters.Add(outputParameter);

            await command.ExecuteNonQueryAsync();

            generatedId = (int)(outputParameter.Value ?? 0);
        }
        return generatedId;
    }

    public static async Task<List<OperationWasteDto>> CreatePreSetupWaste(
        LoadTagDto _LoadTagDto,
        Int16 wasteType,
        Order order,
        IOperationWasteRepo _operationWasteRepo,
        CorrDataDbContext _ctiDbContext)
    {
        var operation = await _ctiDbContext.Operations.Where(x =>
            x.OrderLink == order.OrderLink &&
            x.OperationNo == _LoadTagDto.OperationNo &&
            x.SplitNumber == _LoadTagDto.OPSplitNumber).FirstOrDefaultAsync();
        _LoadTagDto.WasteComments = "Automatically entered by AC4D on completion.";

        var _OperationWasteDto = new List<OperationWasteDto>();
        var OperationWasteDto = new OperationWasteDto()
        {
            OrderOpLink = operation?.OperationLink ?? 0,
            OpCode = _LoadTagDto?.DamageCodeId ?? string.Empty,
            WasteCategory = wasteType,
            WasteDateTime = _LoadTagDto.EndDateTime,
            WasteCount = (int)_LoadTagDto?.PresetupWaste,
            DataInt2301 = wasteType,
            LastEditDateTime = DateTime.Now,
            Remarks = _LoadTagDto?.WasteComments ?? string.Empty,
            DataStr2301 = _LoadTagDto?.MaterialTransactionId ?? string.Empty
        };
        _OperationWasteDto.Add(OperationWasteDto);

        var OperWastes = await _operationWasteRepo.CreateOrUpdatePreSetupWaste(_OperationWasteDto);

        if (operation != null)
        {
            var query = await (from ow in _ctiDbContext.OperationWaste
                               where ow.DataInt2301 == (int)WasteType.Presetup
                               join wr in _ctiDbContext.WastReas on (ow.WasteReasonLink ?? 0) equals (wr.WasteReasonLink)
                               where (wr.WasteCategory == DBConstants.WASTE_CATEGORY_PRE_SETUP) && ow.OrderOpLink == operation.OperationLink
                               select ow.WasteCount).ToListAsync();
            operation.FPiecesPreWaste = query.Sum();
        }

        return OperWastes;
    }
    
    public static async Task<Operation> CheckAndSplitIfJobRunOverMultipleShifts(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation, CorrDataDbContext _ctiDbContext, ILogger logger)
    {
        Operation result = operation;
        int iGoodsOutTotal = operation.FPiecesGoodout ?? 0;
        int _piecesCountedinCounter = 0, _piecesGoodoutCounter = 0, _piecesWasteoutCounter = 0;

        // Check if the job run is over multiple shifts
        var multipleShifts = await _ctiDbContext.ConvertingMachinePerformances
            .Where(cmp => cmp.OperationLink == operation.OperationLink && cmp.DataInt2304 == 1)
            .OrderBy(cmpr => cmpr.ConvertingMachinePerformanceLink)
            .GroupBy(cmp => new { cmp.OperationLink, cmp.EventDateTime, cmp.DataInt2303 })
            .Select(g => g.First())
            .ToListAsync();
        logger.LogInformation($"Task ID : {_MachineTransactionDto.TaskId} run over {multipleShifts.Count()} shifts for operation link : {operation.OperationLink} on machine : {machine.MachineID}");
        if (multipleShifts.Any())
        {
            // Get hold of the cummulative operation Qtys
            var piecesCountedin = operation.FPiecesCountedin ?? 0;
            var piecesGoodout = operation.FPiecesGoodout ?? 0;
            var piecesWasteout = operation.FPiecesWasteout ?? 0;

            // Override the operation with the first shift data
            operation.FPiecesCountedin = multipleShifts.FirstOrDefault()?.PiecesCounted ?? 0;
            operation.FPiecesGoodout = multipleShifts.FirstOrDefault()?.DataInt2301 ?? 0;
            operation.FPiecesWasteout = multipleShifts.FirstOrDefault()?.DataInt2302 ?? 0;

            // If the job run is over multiple shifts, create a new operation for the each shift overrun
            var splitNumber = operation.SplitNumber;
            var opLineUpIndex = operation.OPLineupIndex;

            // Resequence the jobs that are after the current operation 
            List<Operation> resequenceList = await _ctiDbContext.Operations
                                                    .Where(op => op.OPMachineLink == operation.OPMachineLink && op.OPLineupIndex > opLineUpIndex)
                                                    .OrderBy(op => op.OPLineupIndex)
                                                    .ToListAsync();
            foreach (var op in resequenceList)
            {
                op.OPLineupIndex += multipleShifts.Count() + 1;
            }

            foreach (var cmp in multipleShifts)
            {
                // Get the shift link for the current item
                var currentShiftLink = await _ctiDbContext.AreaShift.Where(shft => shft.AreaLink == machine.Arealink && _MachineTransactionDto.EndDateTime >= shft.StartDateTime && _MachineTransactionDto.EndDateTime <= shft.EndDateTime).FirstOrDefaultAsync();

                // Clone the operation
                var newOperation = await CloneOperation(operation, _ctiDbContext);

                newOperation.OPSetupStartDateTime =
                    (operation.OPSetupStartDateTime >= currentShiftLink?.StartDateTime && operation.OPSetupStartDateTime <= currentShiftLink?.EndDateTime)
                    ? operation.OPSetupStartDateTime
                    : (operation.OPSetupStartDateTime < currentShiftLink?.StartDateTime) ? currentShiftLink?.StartDateTime : currentShiftLink?.EndDateTime;
                newOperation.OPSetupStopDateTime =
                    (operation.OPSetupStopDateTime >= currentShiftLink?.StartDateTime && operation.OPSetupStopDateTime <= currentShiftLink?.EndDateTime)
                    ? operation.OPSetupStopDateTime
                    : (operation.OPSetupStopDateTime > currentShiftLink?.EndDateTime) ? currentShiftLink?.EndDateTime : currentShiftLink?.StartDateTime;
                newOperation.OPRunStartDateTime =
                    (operation.OPRunStartDateTime >= currentShiftLink?.StartDateTime && operation.OPRunStartDateTime <= currentShiftLink?.EndDateTime)
                    ? operation.OPRunStartDateTime
                    : (operation.OPRunStartDateTime < currentShiftLink?.StartDateTime) ? currentShiftLink?.StartDateTime : currentShiftLink?.EndDateTime;
                newOperation.OPRunStopDateTime =
                    (operation.OPRunStopDateTime >= currentShiftLink?.StartDateTime && operation.OPRunStopDateTime <= currentShiftLink?.EndDateTime)
                    ? operation.OPRunStopDateTime
                    : (operation.OPRunStopDateTime > currentShiftLink?.EndDateTime) ? currentShiftLink?.EndDateTime : currentShiftLink?.StartDateTime;


                // Set to the next cmp item's value, if available
                var nextCmp = multipleShifts.SkipWhile(x => x != cmp).Skip(1).FirstOrDefault();
                newOperation.FPiecesCountedin = nextCmp?.PiecesCounted ?? piecesCountedin;
                newOperation.FPiecesGoodout = nextCmp?.DataInt2301 ?? piecesGoodout;
                newOperation.FPiecesWasteout = nextCmp?.DataInt2302 ?? piecesWasteout;


                operation.DataInt2305 = operation.OperationLink;
                newOperation.DataInt2305 = operation.OperationLink;
                splitNumber++;
                newOperation.SplitNumber = splitNumber;
                opLineUpIndex++;
                newOperation.OPLineupIndex = opLineUpIndex;
                result = newOperation;
                await _ctiDbContext.Operations.AddAsync(newOperation);
                await _ctiDbContext.SaveChangesAsync();
                logger.LogInformation($"A New Split for Task ID : {_MachineTransactionDto.TaskId} was created with split number {newOperation.SplitNumber} and OPLineupIndex as : {newOperation.OPLineupIndex}");
            }

            var OplistAfterSplits = await _ctiDbContext.Operations.Where(op => op.DataInt2305 == operation.OperationLink).OrderBy(or => or.OperationLink).ToListAsync();
            foreach (var Op in OplistAfterSplits)
            {
                if (Op == OplistAfterSplits.First())
                {
                    // Get the shift link for the current item
                    var FirstShiftLink = await _ctiDbContext.AreaShift.Where(shft => shft.ShiftLink == multipleShifts.FirstOrDefault().DataInt2303).FirstOrDefaultAsync();
                    Op.OPSetupStopDateTime = (operation.OPSetupStopDateTime < FirstShiftLink?.EndDateTime) ? operation.OPSetupStopDateTime : FirstShiftLink?.EndDateTime;
                    Op.OPRunStartDateTime = (operation.OPRunStartDateTime < FirstShiftLink?.EndDateTime) ? operation.OPRunStartDateTime : FirstShiftLink?.EndDateTime;
                    Op.OPRunStopDateTime = (operation.OPRunStopDateTime < FirstShiftLink?.EndDateTime) ? operation.OPRunStopDateTime : FirstShiftLink?.EndDateTime;
                }
                else
                {
                    Op.FPiecesCountedin = Op.FPiecesCountedin - _piecesCountedinCounter;
                    Op.FPiecesGoodout = Op.FPiecesGoodout - _piecesGoodoutCounter;
                    Op.FPiecesWasteout = Op.FPiecesWasteout - _piecesWasteoutCounter;
                }
                _piecesCountedinCounter += Op.FPiecesCountedin ?? 0;
                _piecesGoodoutCounter += Op.FPiecesGoodout ?? 0;
                _piecesWasteoutCounter += Op.FPiecesWasteout ?? 0;
            }

            // Update the right OperationLink in Waste & DownTime Tables
            var wastes = await _ctiDbContext.OperationWaste.Where(OPWaste => OPWaste.OrderOpLink == operation.OperationLink).ToListAsync();
            foreach (var wasteRecord in wastes)
            {
                foreach (var Op in OplistAfterSplits)
                {
                    if (wasteRecord.WasteDateTime >= Op.OPSetupStartDateTime && wasteRecord.WasteDateTime <= Op.OPRunStopDateTime)
                    {
                        wasteRecord.OrderOpLink = Op.OperationLink;
                    }
                }
            }
            var downtimes = await _ctiDbContext.MachineDown.Where(downtime => downtime.ParentOpLink == operation.OperationLink).ToListAsync();
            foreach (var downtime in downtimes)
            {
                foreach (var Op in OplistAfterSplits)
                {
                    if (downtime.PeriodStartDateTime >= Op.OPSetupStartDateTime && downtime.PeriodStartDateTime <= Op.OPRunStopDateTime)
                    {
                        downtime.ParentOpLink = Op.OperationLink;
                    }
                }
            }
            Operation PreviousOp = null;
            foreach (var Op in OplistAfterSplits)
            {
                // Redo the estimates dates for the split operations
                if (PreviousOp != null)
                {
                    UpdateEstimatedDates(Op, PreviousOp);
                    Op.FPiecesplannedin = PreviousOp.FPiecesplannedin - PreviousOp.FPiecesGoodout;
                }
                PreviousOp = Op;
            } 
            
            OplistAfterSplits.ForEach(Op =>
            {
                logger.LogInformation($"Split Operation: OperationLink={Op.OperationLink}, OperationNo={Op.OperationNo}, SplitNumber={Op.SplitNumber}, FPiecesPlannedin={Op.FPiecesplannedin}, FPiecesCountedin={Op.FPiecesCountedin}, FPiecesGoodout={Op.FPiecesGoodout}, FPiecesWasteout={Op.FPiecesWasteout}");
            });

        }
        return result;
    }

    internal static async Task<Operation> CloneOperation(Operation operation, CorrDataDbContext _ctiDbContext)
    {
        // Deep copy all properties from the existing operation to the new one
        var newOperation = new Operation();
        foreach (var prop in typeof(Operation).GetProperties())
        {
            if (prop.CanWrite)
            {
                prop.SetValue(newOperation, prop.GetValue(operation));
            }
        }
        newOperation.OperationLink = await MachineTransactionHelper.GetGeneratedIdAsync("OPERATION_GEN", _ctiDbContext);
        newOperation.OPSetupStartDateTime = null;
        newOperation.OPSetupStopDateTime = null;
        newOperation.OPRunStartDateTime = null;
        newOperation.OPRunStopDateTime = null;

        newOperation.FPiecesCountedin = 0;
        newOperation.FPiecesGoodout = 0;
        newOperation.FPiecesWasteout = 0;
        newOperation.DataInt2305 = 0;                    
        return newOperation;
    }        

}
