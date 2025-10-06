using corr.integration.common;
using corr.integration.ctidb.model;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IOperationRepo : IScopedService
{
    Task<Operation> SplitOperationAsync(Operation Sourceoperation, Machine machine);
    Task<Operation?> GetOperationForMachineSummaryAsync(string machineSummaryId);
    
}