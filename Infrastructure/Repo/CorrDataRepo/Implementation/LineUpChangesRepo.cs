using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;
using corr.integration.ctidb.model;
using Microsoft.Extensions.Logging;
using corr.integration.common.exception;

namespace corr.integration.infrastructure.ctidbrepo;

public class LineUpChangesRepo : ILineUpChangesRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    private readonly ILogger<LineUpChangesRepo> _logger;
    public LineUpChangesRepo(CorrDataDbContext ctiDbContext, IMapper mapper, ILogger<LineUpChangesRepo> logger)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<OperationDto>> MoveJobToTopLineup(Machine? machine, Operation? operation)
    {
        if (machine == null || operation == null)
        {
            throw new ArgumentNullException("Machine or Operation cannot be null.");
        }

        // Retrieve the current running job
        var currentRunningJob = await _ctiDbContext.Operations
            .Where(op => op.OPMachineLink == machine.Arealink && op.OPState == DBConstants.LUISTATE_CURRENT)
            .FirstOrDefaultAsync();

        // Determine the target lineup index
        int toLineupIndex = (currentRunningJob != null)
            ? currentRunningJob.OPLineupIndex + 1
            : 0;

        if (toLineupIndex == 0)
        {
            toLineupIndex = await FindTopLineupIndexAsync(machine);
        }

        // Move the job to the target lineup index
        _logger.LogInformation($"Moving the Operation with Operation link : {operation.OperationLink} to lineup index {toLineupIndex}");
        return await MoveJobTo(machine, operation, toLineupIndex);        
    }

    private async Task<int> FindTopLineupIndexAsync(Machine machine)
    {
        // Retrieve operations with state less than history
        var lineup = await _ctiDbContext.Operations
            .Where(op => op.OPMachineLink == machine.Arealink && op.OPState < DBConstants.LUISTATE_HISTORY)
            .OrderBy(op => op.OPLineupIndex)
            .ToListAsync();

        if (lineup.Any())
        {
            return lineup.Min(op => op.OPLineupIndex);
        }

        // Retrieve operations with state greater than or equal to history
        var lastOperation = await _ctiDbContext.Operations
            .Where(op => op.OPMachineLink == machine.Arealink && op.OPState >= DBConstants.LUISTATE_HISTORY)
            .OrderBy(op => op.OPLineupIndex)
            .LastOrDefaultAsync();


        return lastOperation?.OPLineupIndex + 1 ?? 0;
    }

    public async Task<List<OperationDto>> MoveJobTo(Machine? machine, Operation? operation, int toLineupIndex)
    {
        var _resequenceListDto = new List<OperationDto>();
        if (operation == null)
        {
            throw new ArgumentNullException(nameof(operation));
        }

        List<Operation> resequenceList = new();

        // Check if the job is the next to run
        var isNextJobToRun = await IsNextJobToRun(machine, operation);
        if (!isNextJobToRun)
        {
            var originalLineupIndex = operation.OPLineupIndex;

            // Temporarily set the operation's lineup index to -1
            operation.OPLineupIndex = -1;

            // Retrieve and resequence operations
            resequenceList = await _ctiDbContext.Operations
                .Where(op => op.OPMachineLink == operation.OPMachineLink &&
                             op.OPLineupIndex >= toLineupIndex &&
                             op.OPLineupIndex <= originalLineupIndex)
                .OrderBy(op => op.OPLineupIndex)
                .ToListAsync();

            foreach (var op in resequenceList)
            {
                op.OPLineupIndex++;
                _resequenceListDto.Add(_mapper.Map<OperationDto>(op));
            }

            // Set the operation's lineup index to the target index
            operation.OPLineupIndex = toLineupIndex;
        }

        return _resequenceListDto;
    }

    public async Task<bool> IsNextJobToRun(Machine? machine, Operation? operation)
    {
        var GetFirstJob = await GetAfterHistoryLineup(machine);
        return (operation.OperationLink == GetFirstJob?.FirstOrDefault().OperationLink) ? true : false;
    }


    public async Task<List<Operation>> GetCommittedLineup(Machine machine) =>
                            await _ctiDbContext.Operations.Where(op => op.OPMachineLink == machine.Arealink && op.OPState == DBConstants.LUISTATE_COMMITTED).OrderBy(op => op.OPLineupIndex).ToListAsync();
    public async Task<List<Operation>> GetBeforeCommittedLineup(Machine machine) =>
                            await _ctiDbContext.Operations.Where(op => op.OPMachineLink == machine.Arealink && op.OPState > DBConstants.LUISTATE_COMMITTED && op.OPState < DBConstants.LUISTATE_HISTORY)
                                    .OrderBy(op => op.OPLineupIndex).ToListAsync();
    public async Task<List<Operation>> GetAfterCommittedLineup(Machine machine) =>
                            await _ctiDbContext.Operations.Where(op => op.OPMachineLink == machine.Arealink && op.OPState < DBConstants.LUISTATE_COMMITTED).OrderBy(op => op.OPLineupIndex).ToListAsync();
    public async Task<List<Operation>> GetAfterHistoryLineup(Machine? machine) =>
                            await _ctiDbContext.Operations.Where(op => op.OPMachineLink == machine.Arealink && op.OPState < DBConstants.LUISTATE_HISTORY)
                                    .OrderBy(op => op.OPLineupIndex).ToListAsync();

    public async Task<int> FindLastCommitedPositionForMachine(Machine? machine, Operation? operation)
    {

        var LastCommitedPosition = await _ctiDbContext.Operations.Where(op => op.OPMachineLink == machine.Arealink && op.OPState >= DBConstants.LUISTATE_COMMITTED)
                                        .OrderBy(op => op.OPLineupIndex).LastOrDefaultAsync();

        return LastCommitedPosition?.OPLineupIndex + 1 ?? 1;

    }   

    public async Task<Operation> FindLastCommitedTask(Machine? machine)
    {
        return await _ctiDbContext.Operations.Where(op => op.OPMachineLink == machine.Arealink && op.OPState >= DBConstants.LUISTATE_COMMITTED)
                                        .OrderBy(op => op.OPLineupIndex).LastOrDefaultAsync();
                           
    }         
                  
}