using corr.integration.domain;
using eps.radius.common.Interface;
using corr.integration.ctidb.model;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IMachineDowntimeRepo : IScopedService
{
    Task<List<MachineTransactionDto>> HandleMachineDownTimeCommand(MachineTransactionDto _MachineTransactionDto, Machine machine, Operation operation);
}