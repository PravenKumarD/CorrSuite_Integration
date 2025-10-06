using corr.integration.domain;
using eps.radius.common.Interface;
using corr.integration.ctidb.model;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IMachineRunRepo : IScopedService
{
    Task<List<MachineTransactionDto>> HandleJobRunCommand(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation);
}