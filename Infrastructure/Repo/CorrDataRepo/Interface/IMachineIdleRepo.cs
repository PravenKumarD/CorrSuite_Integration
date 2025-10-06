using corr.integration.domain;
using eps.radius.common.Interface;
using corr.integration.ctidb.model;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IMachineIdleRepo : IScopedService
{
    Task<List<MachineTransactionDto>> HandleMachineIdleCommand(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation);
}