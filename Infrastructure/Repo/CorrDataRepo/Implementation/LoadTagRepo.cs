using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.ctidb.model;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;
using corr.integration.common.exception;
using corr.integration.infrastructure.helpers;
using Microsoft.Extensions.Logging;

namespace corr.integration.infrastructure.ctidbrepo;
public class LoadTagRepo : ILoadTagRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly ITransactRepo _transactRepo;
    private readonly IMapper _mapper;
    private readonly IOperationWasteRepo _operationWasteRepo;
    private readonly ILogger<LoadTagRepo> _logger;
    public LoadTagRepo(CorrDataDbContext ctiDbContext, IMapper mapper, ITransactRepo transactRepo, IOperationWasteRepo operationWasteRepo, ILogger<LoadTagRepo> logger)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
        _transactRepo = transactRepo;
        _operationWasteRepo = operationWasteRepo;
        _logger = logger;
    }

    public async Task<List<LoadTagDto>> CreateOrUpdateLoadTag(List<LoadTagDto> loadTagsDto)
    {
        _logger.LogInformation($"Entering Create/Update LoadTag for : {loadTagsDto.Count} LoadTags");
        var _loadTagsDto = new List<LoadTagDto>();
        
        foreach (var loadTagDto in loadTagsDto)
        {
            var machine = await _ctiDbContext.Machines.Where(x => x.MachineID == loadTagDto.AutoCountMachineId).FirstOrDefaultAsync();
            if (machine == null)
            {
                throw new CorrIntgBizException($"Machine with ID {loadTagDto.AutoCountMachineId} not found.");
            }            
            var order = await _ctiDbContext.Orders.Where(x => 
            x.OrderId == loadTagDto.OrderID && 
            (loadTagDto.PartID == "0" ? string.IsNullOrWhiteSpace(x.PartId) : x.PartId == loadTagDto.PartID) && 
            (loadTagDto.SplitNumber == 0 ? x.SplitNumber == null : x.SplitNumber == loadTagDto.SplitNumber)).FirstOrDefaultAsync();
            if (order == null)
            {
                throw new CorrIntgBizException($"Order with ID {loadTagDto.OrderID}, {loadTagDto.PartID}, {loadTagDto.SplitNumber} not found.");
            }     
            var operation = await _ctiDbContext.Operations.Where(x => 
            x.OrderLink == order.OrderLink && 
            x.OperationNo == loadTagDto.OperationNo && 
            x.SplitNumber == loadTagDto.OPSplitNumber).FirstOrDefaultAsync();
            if (operation == null)
            {
                throw new CorrIntgBizException($"Operation with OrderLink {loadTagDto.OriginalOrderLink}, OperationNo {loadTagDto.OperationNo}, SplitNumber {loadTagDto.OPSplitNumber} not found.");
            }  
            var lastOperation = await _ctiDbContext.Operations.Where(x => x.OrderLink == operation.OrderLink)
                                                              .OrderBy(o => o.OperationNo)
                                                              .LastOrDefaultAsync();
            var UnitLocation = (lastOperation?.OperationLink == operation.OperationLink) ? 80 : 77;                                                  
            var loadTagStation = await _ctiDbContext.LoadTagStation.Where(x => x.MachineLink == machine.Arealink && x.Status == UnitLocation).FirstOrDefaultAsync();
            var _LoadTag = await _ctiDbContext.LoadtagData.Where(x => x.TagNumber == loadTagDto.TagNumber).FirstOrDefaultAsync();
            if (_LoadTag is not null)
            {
                _LoadTag.SheetsPerload = loadTagDto.SheetsPerload;
                var loadTagDtoUpdated = _mapper.Map<LoadTagDto>(_LoadTag);
                loadTagDtoUpdated.LoadTagStationStatus = loadTagStation?.Status ?? 0;
                loadTagDtoUpdated.CreateTransact = false;
                var transactsDto = _transactRepo.CreateLoadTagTransact(new List<LoadTagDto> { loadTagDtoUpdated });
                _logger.LogInformation($"Updated LoadTag unit quantity with value: {loadTagDto.SheetsPerload}");
            }
            else
            {
                loadTagDto.LoadtagIdx = order.OrderLink;
                loadTagDto.OriginalOrderLink = order.OrderLink;
                loadTagDto.OperationLink = operation.OperationLink;
                loadTagDto.LoadIdx = (_ctiDbContext.LoadtagData.Where(x => x.LoadtagIdx == loadTagDto.LoadtagIdx).Max(x => (int?)x.LoadIdx) ?? 0) + 1;
                loadTagDto.LoadNumber = (
                    _ctiDbContext.LoadtagData
                        .Where(x => x.LoadtagIdx == loadTagDto.LoadtagIdx && x.OperationNo == loadTagDto.OperationNo)
                        .OrderByDescending(x => x.LoadtagIdx)
                        .ThenByDescending(x => x.OperationNo)
                        .ThenByDescending(x => x.LoadIdx)
                        .FirstOrDefault()?.LoadNumber is string loadNumberStr
                    && int.TryParse(loadNumberStr, out var loadNumber)
                ) ? (loadNumber + 1).ToString() : "1";
                loadTagDto.StacksPerload = 1;
                loadTagDto.StationIdx = loadTagStation?.StationIdx ?? 0;
                loadTagDto.LoadTagStationStatus = loadTagStation?.Status ?? 0;
                _LoadTag = _mapper.Map<LoadTag_Data>(loadTagDto);
                await _ctiDbContext.LoadtagData.AddAsync(_LoadTag);
                _logger.LogInformation($"New LoadTag unit has been created with - loadtagidx: {_LoadTag.LoadtagIdx} - tag number: {_LoadTag.TagNumber} - Station name: {loadTagStation?.StationName ?? ""} - location idx: {_LoadTag.StationIdx}");
                loadTagDto.CreateTransact = true;
                var transactsDto = _transactRepo.CreateLoadTagTransact(new List<LoadTagDto> { loadTagDto });                
            }
            _loadTagsDto.Add(_mapper.Map<LoadTagDto>(_LoadTag));
            
        }
        await _ctiDbContext.SaveChangesAsync();
        return _loadTagsDto;
    }

    public async Task<List<LoadTagDto>> CreateOrUpdateMaterialTxn(List<LoadTagDto> loadTagsDto) 
    {
        var _loadTagsDto = new List<LoadTagDto>();
        
        foreach (var loadTagDto in loadTagsDto)
        {
            
            var _LoadTag = await _ctiDbContext.LoadtagData.Where(x => x.TagNumber == loadTagDto.TagNumber).FirstOrDefaultAsync();
            if (_LoadTag is null)
            {
                throw new CorrIntgBizException($"LoadTagData with TagNumber {loadTagDto.TagNumber} not found.");
            }

            var machine = await _ctiDbContext.Machines.Where(x => x.MachineID == loadTagDto.AutoCountMachineId).FirstOrDefaultAsync();
            if (machine == null)
            {
                throw new CorrIntgBizException($"Machine with ID {loadTagDto.AutoCountMachineId} not found.");
            }

            var order = await _ctiDbContext.Orders.Where(x => 
            x.OrderId == loadTagDto.OrderID && 
            (loadTagDto.PartID == "0" ? string.IsNullOrWhiteSpace(x.PartId) : x.PartId == loadTagDto.PartID) && 
            (loadTagDto.SplitNumber == 0 ? x.SplitNumber == null : x.SplitNumber == loadTagDto.SplitNumber)).FirstOrDefaultAsync();
            if (order == null)
            {
                throw new CorrIntgBizException($"Order with ID {loadTagDto.OrderID}, {loadTagDto.PartID}, {loadTagDto.SplitNumber} not found.");
            }
            var operation = await _ctiDbContext.Operations.Where(x => x.OrderLink == order.OrderLink)
                                                          .OrderByDescending(s => s.OperationNo)
                                                          .ThenByDescending(s => s.SplitNumber)
                                                          .Where(x => x.OperationNo < loadTagDto.OperationNo)
                                                          .FirstOrDefaultAsync();
            var iOperationNo = operation?.OperationNo ?? 0;

            if (loadTagDto.PresetupWaste > 0)
            {
                await MachineTransactionHelper.CreatePreSetupWaste(loadTagDto, (short)WasteType.Presetup, order, _operationWasteRepo, _ctiDbContext);
            }

            if (loadTagDto.RemainingQuantity <= 0)
            {
                _LoadTag.StationIdx = _ctiDbContext.LoadTagStation.Where(x => x.MachineLink == machine.Arealink && (x.Status == 70)).FirstOrDefaultAsync().Result?.StationIdx ?? 0;
                _logger.LogInformation($"Move units to Consumed at converting location to StationIdx: {_LoadTag?.StationIdx ?? 0}");
            }
            else
            {
                _LoadTag.SheetsPerload = (int)(loadTagDto.GrossQuantity ?? 0);
                _LoadTag.StationIdx = _ctiDbContext.LoadTagStation.Where(x => x.MachineLink == machine.Arealink && (x.Status == 70)).FirstOrDefaultAsync().Result?.StationIdx ?? 0;

            }            
            _loadTagsDto.Add(_mapper.Map<LoadTagDto>(_LoadTag));

            if (loadTagDto.RemainingQuantity > 0)
            {
                var loadTagStation = _ctiDbContext.LoadTagStation.Where(x => x.MachineLink == machine.Arealink && (x.Status == 75)).FirstOrDefaultAsync().Result;
                var newLoadTag = new LoadTag_Data
                {
                    LoadtagIdx = order.OrderLink,
                    LoadIdx = (_ctiDbContext.LoadtagData.Where(x => x.LoadtagIdx == order.OrderLink).Max(x => (int?)x.LoadIdx) ?? 0) + 1,
                    LoadNumber = (
                        _ctiDbContext.LoadtagData
                        .Where(x => x.LoadtagIdx == order.OrderLink && x.OperationNo == iOperationNo)
                        .OrderByDescending(x => x.LoadtagIdx)
                        .ThenByDescending(x => x.OperationNo)
                        .ThenByDescending(x => x.LoadIdx)
                        .FirstOrDefault()?.LoadNumber is string loadNumberStr
                        && int.TryParse(loadNumberStr, out var loadNumber)
                    ) ? (loadNumber + 1).ToString() : "1",
                    SheetsPerload = (int)(loadTagDto.RemainingQuantity ?? 0),
                    StacksPerload = 1,
                    TagNumber = _ctiDbContext.LoadtagData.OrderByDescending(x => x.TagNumber).FirstOrDefault()?.TagNumber + 1,
                    StationIdx = loadTagStation?.StationIdx ?? 0,
                    LoadCreationTime = DateTime.Now,
                    OperationNo = iOperationNo,
                    OperationLink = operation?.OperationLink,
                    OriginalOrderLink = order.OrderLink
                };
                var _newLoadTag = _mapper.Map<LoadTagDto>(newLoadTag);
                await _ctiDbContext.LoadtagData.AddAsync(newLoadTag);
                _loadTagsDto.Add(_newLoadTag);
                _logger.LogInformation($"New LoadTag unit has been created for consumed units with - loadtagidx: {newLoadTag.LoadtagIdx} - tag number: {newLoadTag.TagNumber} - Station name: {loadTagStation?.StationName ?? ""} - location idx: {loadTagStation?.StationIdx ?? 0} for remaining quantity: {loadTagDto.RemainingQuantity}");
                _newLoadTag.CreateTransact = true;
                _newLoadTag.LoadTagStationStatus = loadTagStation?.Status ?? 0;
                var transactsDto = _transactRepo.CreateLoadTagTransact(new List<LoadTagDto> { _newLoadTag });                
            }

        }
        await _ctiDbContext.SaveChangesAsync();
        return _loadTagsDto;
    }    
}