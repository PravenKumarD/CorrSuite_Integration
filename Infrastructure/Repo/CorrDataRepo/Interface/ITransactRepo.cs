using corr.integration.domain;
using eps.radius.common.Interface;
using corr.integration.ctidb.model;

namespace corr.integration.infrastructure.ctidbrepo;

public interface ITransactRepo : IScopedService
{
    Task<List<TransactDto>> CreateLoadTagTransact(List<LoadTagDto> _LoadTagsDto);
    Task<TransactDto> CreateTransactionRecordForConvertingStatusChange(int transactionType, Operation operation, int StatusOrState);
    Task<TransactDto> ChangeMachineStatus(int transactionType, int areaLink, int machineStatus, int machineRate);
    Task<TransactDto> NewMachineStatusAvailable(int transactionType, int machineLink, int machineStatus);
    Task<TransactDto> NewMachineStatusAvailable(int transactionType, Operation operation, int machineStatus);
    Task<TransactDto> MachineLineupModified(int transactionType, int nAreaLink, int nNumberOfItemsAdded, int nNumberOfItemsMoved, int nNumberOfItemsDeleted);
    Task<TransactDto> ObjectAddedModified(int transactionType, int primaryKeyObject, int objectType);
    Task<TransactDto> LineupItemSplit(int transactionType, int nAreaLink, int originalOperationLink, int operationLink, int splitCount);
    Task<TransactDto> LineupItemMoved(int transactionType, int operationLink, int orderLink, int sourceMachineLink, int sourceMachineIndex, int destinationMachineNewIndex, int destinationMachineLink);
    Task<TransactDto> OrderModified(int transactionType, string OrderID, string PartID, int plantlink, int orderLink, int OrderSplitnumber);
}