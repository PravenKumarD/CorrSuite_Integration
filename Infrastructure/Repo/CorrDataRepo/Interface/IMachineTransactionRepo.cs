using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IMachineTransactionRepo : IScopedService
{
    Task<List<MachineTransactionDto>> CreateOrUpdateMachineTransaction(List<MachineTransactionDto> _MachineTransactionsDto);
}