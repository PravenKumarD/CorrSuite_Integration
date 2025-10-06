using corr.integration.domain;
using eps.radius.common.Interface;
using corr.integration.ctidb.model;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IMachineSetupRepo : IScopedService
{
    Task<List<MachineTransactionDto>> HandleJobSetupCommand(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation);
}