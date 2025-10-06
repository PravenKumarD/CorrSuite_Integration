using corr.integration.domain;
using eps.radius.common.Interface;
using Operation = corr.integration.ctidb.model.Operation;

namespace corr.integration.infrastructure.ctidbrepo;

public interface IOperationWasteRepo : IScopedService
{
    Task<List<OperationWasteDto>> CreateOrUpdateOperationWaste(List<OperationWasteDto> _OperationWasteDto);
    Task<List<OperationWasteDto>> CreateOrUpdatePreSetupWaste(List<OperationWasteDto> _OperationWasteDto);

    Task RemoveOperationOrPreSetupWaste(Operation operation);
}