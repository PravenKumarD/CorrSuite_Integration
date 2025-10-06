using corr.integration.domain;
using eps.radius.common.Interface;
using corr.integration.ctidb.model;

namespace corr.integration.infrastructure.ctidbrepo;

public interface ILineUpChangesRepo : IScopedService
{
    Task<List<OperationDto>> MoveJobToTopLineup(Machine? machine, Operation? operation);

    Task<int> FindLastCommitedPositionForMachine(Machine? machine, Operation? operation);

    Task<List<Operation>> GetAfterHistoryLineup(Machine? machine);

    Task<List<OperationDto>> MoveJobTo(Machine? machine, Operation? operation, int toLineupIndex);
    
    Task<Operation> FindLastCommitedTask(Machine? machine);
}