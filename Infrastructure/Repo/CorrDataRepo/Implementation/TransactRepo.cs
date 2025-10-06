using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.ctidb.model;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace corr.integration.infrastructure.ctidbrepo;
public class TransactRepo : ITransactRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    private readonly ILogger<TransactRepo> _logger;
    public TransactRepo(CorrDataDbContext ctiDbContext, IMapper mapper, ILogger<TransactRepo> logger)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<TransactDto>> CreateLoadTagTransact(List<LoadTagDto> _LoadTagsDto)
    {
        var _TransactDto = new List<TransactDto>();
        
        foreach (var LoadTagDto in _LoadTagsDto)
        {
            
            var _Transact = new Transact();
              
            _Transact.NodeLink =  -1;
            _Transact.ApplicationID = 5273;
            _Transact.TransactionType = LoadTagDto.CreateTransact ? 250 : 251;  
            _Transact.ObjectType = 1020;
            _Transact.DataInt1 = LoadTagDto.TagNumber; 
            _Transact.DataInt2 = LoadTagDto.LoadtagIdx;
            _Transact.DataInt3 = LoadTagDto.OperationNo;
            _Transact.DataInt4 = Int32.Parse(LoadTagDto.LoadNumber);
            _Transact.DataInt5 = LoadTagDto.SheetsPerload;
            _Transact.DataInt6 = LoadTagDto.StacksPerload;
            _Transact.DataInt7 = LoadTagDto.StationIdx;
            _Transact.DataInt8 = LoadTagDto.LoadTagStationStatus;
            _Transact.EventDateTime = DateTime.Now;
            await _ctiDbContext.Transacts.AddAsync(_Transact);
            _TransactDto.Add(_mapper.Map<TransactDto>(_Transact));
            _logger.LogInformation($"Created Transaction with TransactionType : {_Transact.TransactionType} for LoadTag with TagNumber : {LoadTagDto.TagNumber}");
        }
        
        return _TransactDto;
    }

    public async Task<TransactDto> CreateTransactionRecordForConvertingStatusChange(int transactionType, Operation operation, int StatusOrState)
    {
        var _Transact = new Transact();
        _Transact.NodeLink = -1;
        _Transact.ApplicationID = 5273;
        _Transact.TransactionType = transactionType;
        _Transact.ObjectType = 1009;
        _Transact.DataInt1 = operation.OPMachineLink;
        _Transact.DataInt2 = operation.OperationLink;
        _Transact.DataInt3 = StatusOrState;
        _Transact.DataStr1 = operation.OPLineupItemID;
        _Transact.DataStr2 = formatTransactionDateTime(operation.OPSetupStartDateTime);
        _Transact.DataStr3 = formatTransactionDateTime(operation.OPRunStopDateTime);
        _Transact.Dataflt1 = operation.FPiecesGoodout;
        _Transact.Dataflt2 = operation.FPiecesWasteout;
        _Transact.Dataflt3 = -1;
        _Transact.Dataflt4 = -1;
        _Transact.Dataflt5 = -1;
        _Transact.Dataflt6 = -1;
        _Transact.EventDateTime = DateTime.Now;
        await _ctiDbContext.Transacts.AddAsync(_Transact);
        _logger.LogInformation($"Created Transaction with TransactionType : {transactionType} for Operation : {operation.OperationLink} with StatusOrState : {StatusOrState}");
        return _mapper.Map<TransactDto>(_Transact);
    }

    public async Task<TransactDto> ChangeMachineStatus(int transactionType, int areaLink, int machineStatus, int machineRate)
    {
        var _Transact = new Transact();
        _Transact.NodeLink = -1;
        _Transact.ApplicationID = 5273;
        _Transact.TransactionType = transactionType;
        _Transact.ObjectType = 0;
        _Transact.DataInt1 = areaLink;
        _Transact.DataInt2 = machineStatus;
        _Transact.DataInt3 = machineRate;
        _Transact.EventDateTime = DateTime.Now;
        await _ctiDbContext.Transacts.AddAsync(_Transact);
        _logger.LogInformation($"Created Transaction with TransactionType : {transactionType} for machinelink : {areaLink} with machineStatus : {machineStatus}");
        return _mapper.Map<TransactDto>(_Transact);
    }    

    public async Task<TransactDto> NewMachineStatusAvailable(int transactionType, int machineLink, int machineStatus)
    {
        var _Transact = new Transact();
        _Transact.NodeLink = -1;
        _Transact.ApplicationID = 5273;
        _Transact.TransactionType = transactionType;
        _Transact.ObjectType = 0;

        _Transact.DataInt1 = machineLink;
        _Transact.DataInt2 = 0;
        _Transact.DataInt3 = 0;
        _Transact.DataInt4 = machineStatus;
        _Transact.DataInt5 = 0;
        _Transact.DataInt6 = 0;
        _Transact.Dataflt1 = 0;
        _Transact.Dataflt2 = 0;  
        _Transact.Dataflt3 = -1;
        _Transact.Dataflt4 = -1;
        _Transact.Dataflt5 = -1;
        _Transact.Dataflt6 = -1;              
        _Transact.EventDateTime = DateTime.Now;
        _Transact.DataStr1 = string.Empty;
        await _ctiDbContext.Transacts.AddAsync(_Transact);
        _logger.LogInformation($"Created Transaction with TransactionType : {transactionType} for machinelink : {machineLink} with machineStatus : {machineStatus}");
        return _mapper.Map<TransactDto>(_Transact);
    }

    public async Task<TransactDto> NewMachineStatusAvailable(int transactionType, Operation operation, int machineStatus)
    {
        var _Transact = new Transact();
        _Transact.NodeLink = -1;
        _Transact.ApplicationID = 5273;
        _Transact.TransactionType = transactionType;
        _Transact.ObjectType = 0;

        _Transact.DataInt1 = operation.OPMachineLink;
        _Transact.DataInt2 = operation.OperationLink;
        _Transact.DataInt3 = 0;
        _Transact.DataInt4 = machineStatus;
        _Transact.DataInt5 = operation.OPStatus;
        _Transact.DataInt6 = operation.OPState;
        _Transact.Dataflt1 = operation.FPiecesGoodout;
        _Transact.Dataflt2 = operation.FPiecesWasteout;  
        _Transact.Dataflt3 = -1;
        _Transact.Dataflt4 = -1;
        _Transact.Dataflt5 = -1;
        _Transact.Dataflt6 = -1;              
        _Transact.EventDateTime = DateTime.Now;
        _Transact.DataStr1 = operation.OPLineupItemID;
        await _ctiDbContext.Transacts.AddAsync(_Transact);
        _logger.LogInformation($"Created Transaction with TransactionType : {transactionType} for Operation : {operation.OperationLink} with machineStatus : {machineStatus}");
        return _mapper.Map<TransactDto>(_Transact);
    }

    public async Task<TransactDto> MachineLineupModified(int transactionType, int nAreaLink, int nNumberOfItemsAdded, int nNumberOfItemsMoved, int nNumberOfItemsDeleted)
    {
        var _Transact = new Transact();
        _Transact.NodeLink = -1;
        _Transact.ApplicationID = 5273;
        _Transact.TransactionType = transactionType;
        _Transact.ObjectType = DBConstants.OBJ_OPERAT;
        _Transact.DataInt1 = nAreaLink;
        _Transact.DataInt2 = nNumberOfItemsAdded;
        _Transact.DataInt3 = nNumberOfItemsMoved;
        _Transact.DataInt4 = nNumberOfItemsDeleted;
        _Transact.EventDateTime = DateTime.Now;
        await _ctiDbContext.Transacts.AddAsync(_Transact);
        _logger.LogInformation($"Created Transaction with TransactionType : {transactionType} for machinelink : {nAreaLink} with items added : {nNumberOfItemsAdded}");
        return _mapper.Map<TransactDto>(_Transact);
    }

    public async Task<TransactDto> ObjectAddedModified(int transactionType, int primaryKeyObject, int objectType)
    {
        var _Transact = new Transact();
        _Transact.NodeLink = -1;
        _Transact.ApplicationID = 5273;
        _Transact.TransactionType = transactionType;
        _Transact.ObjectType = objectType;
        _Transact.DataInt1 = primaryKeyObject;
        _Transact.EventDateTime = DateTime.Now;
        await _ctiDbContext.Transacts.AddAsync(_Transact);
        _logger.LogInformation($"Created Transaction with TransactionType : {transactionType} for objectType : {objectType} with primaryKeyObject : {primaryKeyObject}");
        return _mapper.Map<TransactDto>(_Transact);        
    }

    public async Task<TransactDto> LineupItemSplit(int transactionType, int nAreaLink, int originalOperationLink, int operationLink, int splitCount)
    {
        var _Transact = new Transact();
        _Transact.NodeLink = -1;
        _Transact.ApplicationID = 5273;
        _Transact.TransactionType = transactionType;
        _Transact.ObjectType = DBConstants.OBJ_OPERAT;
        _Transact.DataInt1 = nAreaLink;
        _Transact.DataInt2 = originalOperationLink;
        _Transact.DataInt3 = operationLink;
        _Transact.DataInt4 = splitCount;
        _Transact.EventDateTime = DateTime.Now;        
        await _ctiDbContext.Transacts.AddAsync(_Transact);
        _logger.LogInformation($"Created Transaction with TransactionType : {transactionType} for source operation : {originalOperationLink} with splitted operation as : {operationLink} for remaining planned pieces as : {splitCount}");
        return _mapper.Map<TransactDto>(_Transact);          
    }
    public async Task<TransactDto> LineupItemMoved(int transactionType, int operationLink, int orderLink, int sourceMachineLink, int sourceMachineIndex, int destinationMachineNewIndex, int destinationMachineLink)
    {
        var _Transact = new Transact();
        _Transact.NodeLink = -1;
        _Transact.ApplicationID = 5273;
        _Transact.TransactionType = transactionType;
        _Transact.ObjectType = DBConstants.OBJ_OPERAT;
        _Transact.DataInt1 = operationLink;
        _Transact.DataInt2 = orderLink;
        _Transact.DataInt3 = 0;
        _Transact.DataInt4 = 0;
        _Transact.DataInt5 = 0;
        _Transact.DataStr1 = string.Empty;
        _Transact.Dataflt1 = sourceMachineLink;
        _Transact.Dataflt2 = sourceMachineIndex;
        _Transact.Dataflt3 = destinationMachineLink;
        _Transact.Dataflt4 = destinationMachineNewIndex;
        _Transact.EventDateTime = DateTime.Now;        
        await _ctiDbContext.Transacts.AddAsync(_Transact);
        _logger.LogInformation($"Created Transaction with TransactionType : {transactionType} for machinelink : {destinationMachineLink} with LineupIndex as : {destinationMachineNewIndex}");
        return _mapper.Map<TransactDto>(_Transact);             
    }

    public async Task<TransactDto> OrderModified(int transactionType, string OrderID, string PartID, int plantlink, int orderLink, int OrderSplitnumber)
    {
        var _Transact = new Transact();
        _Transact.NodeLink = -1;
        _Transact.ApplicationID = 5273;
        _Transact.TransactionType = transactionType;
        _Transact.ObjectType = DBConstants.OBJ_OPERAT;
        _Transact.DataStr1 = OrderID;
        _Transact.DataStr2 = PartID;                
        _Transact.DataInt1 = plantlink;
        _Transact.DataInt2 = orderLink;
        _Transact.DataInt3 = OrderSplitnumber;
        _Transact.EventDateTime = DateTime.Now;        
        await _ctiDbContext.Transacts.AddAsync(_Transact);
        _logger.LogInformation($"Created Transaction with TransactionType : {transactionType} for OrderID : {OrderID}, PartID : {PartID}, plantlink : {plantlink}, orderLink : {orderLink}, OrderSplitnumber : {OrderSplitnumber}");
        return _mapper.Map<TransactDto>(_Transact);             
    }    


    static string formatTransactionDateTime(DateTime? date) => date.HasValue ? date.Value.ToString("MM/dd/yyyy HH:mm") : string.Empty;
}