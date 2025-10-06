using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using corr.integration.ctidb.model;
using Microsoft.EntityFrameworkCore;
using corr.integration.infrastructure.helpers;

namespace corr.integration.infrastructure.ctidbrepo;

public class OperationWasteRepo : IOperationWasteRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    public OperationWasteRepo(CorrDataDbContext ctiDbContext, IMapper mapper)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
    }

    public async Task<List<OperationWasteDto>> CreateOrUpdateOperationWaste(List<OperationWasteDto> _OperationWasteDto)
    {
        var OperationWasteDto = new List<OperationWasteDto>();

        foreach (var _OperationWasteItemDto in _OperationWasteDto)
        {
            var _ExistingOperWaste = await _ctiDbContext.OperationWaste.Where(x => x.DataStr2302 == _OperationWasteItemDto.DataStr2302).FirstOrDefaultAsync();
            if (_ExistingOperWaste is not null)
            {
                _ExistingOperWaste.WasteCount = _OperationWasteItemDto.WasteCount;
                _ExistingOperWaste.WasteReasonLink = await GetWasteReasonLink(_OperationWasteItemDto);
                _ExistingOperWaste.LastEditDateTime = _OperationWasteItemDto.WasteDateTime;
                OperationWasteDto.Add(_mapper.Map<OperationWasteDto>(_ExistingOperWaste));
            }
            else
            {
                var _OperWast = new OperWast();
                _OperWast.OpWasteLink = await MachineTransactionHelper.GetGeneratedIdAsync("OPERWAST_GEN", _ctiDbContext);
                _OperWast.OrderOpLink = _OperationWasteItemDto.OrderOpLink;
                _OperWast.WasteReasonLink = await GetWasteReasonLink(_OperationWasteItemDto);
                _OperWast.WasteDateTime = _OperationWasteItemDto.WasteDateTime;
                _OperWast.WasteCount = _OperationWasteItemDto.WasteCount;
                _OperWast.DataInt2301 = _OperationWasteItemDto.DataInt2301;
                _OperWast.LastEditDateTime = DateTime.Now;
                _OperWast.Remarks = _OperationWasteItemDto.Remarks;
                _OperWast.DataStr2301 = _OperationWasteItemDto.DataStr2301;
                _OperWast.DataStr2302 = _OperationWasteItemDto.DataStr2302;
                OperationWasteDto.Add(_mapper.Map<OperationWasteDto>(_OperWast));
                await _ctiDbContext.OperationWaste.AddAsync(_OperWast);
                await _ctiDbContext.SaveChangesAsync();
            }

        }
        return OperationWasteDto;
    }


    public async Task<int> GetWasteReasonLink(OperationWasteDto _OperationWasteDto)
    {
        var OpCode = _OperationWasteDto.OpCode.StartsWith("W") ? _OperationWasteDto.OpCode.Substring(1).Trim() : "";
        var defaultWaste = await _ctiDbContext.WastReas.FirstOrDefaultAsync(wr => wr.WasteCategory == _OperationWasteDto.WasteCategory);

        var defaultWasteLink = defaultWaste?.WasteReasonLink ?? 0;
        if (String.IsNullOrEmpty(OpCode))
            return defaultWasteLink;
        else
        {
            var waste = await _ctiDbContext.WastReas.FirstOrDefaultAsync(w => w.WasteReasonLink.ToString() == OpCode);
            return (waste == null) ? defaultWasteLink : waste.WasteReasonLink;

        }
    }

    public async Task<List<OperationWasteDto>> CreateOrUpdatePreSetupWaste(List<OperationWasteDto> _OperationWasteDto)
    {
        var OperationWasteDto = new List<OperationWasteDto>();

        foreach (var _OperationWasteItemDto in _OperationWasteDto)
        {

            var _OperWast = new OperWast();
            _OperWast.OpWasteLink = await MachineTransactionHelper.GetGeneratedIdAsync("OPERWAST_GEN", _ctiDbContext);
            _OperWast.OrderOpLink = _OperationWasteItemDto.OrderOpLink;
            _OperWast.WasteReasonLink = await GetWasteReasonLink(_OperationWasteItemDto);
            _OperWast.WasteDateTime = _OperationWasteItemDto.WasteDateTime;
            _OperWast.WasteCount = _OperationWasteItemDto.WasteCount;
            _OperWast.DataInt2301 = _OperationWasteItemDto.DataInt2301;
            _OperWast.LastEditDateTime = DateTime.Now;
            _OperWast.Remarks = _OperationWasteItemDto.Remarks;
            _OperWast.DataStr2301 = _OperationWasteItemDto.DataStr2301;
            _OperWast.DataStr2302 = _OperationWasteItemDto.DataStr2302;
            OperationWasteDto.Add(_mapper.Map<OperationWasteDto>(_OperWast));
            await _ctiDbContext.OperationWaste.AddAsync(_OperWast);
            await _ctiDbContext.SaveChangesAsync();

        }
        return OperationWasteDto;
    }  

    public async Task RemoveOperationOrPreSetupWaste(Operation operation)
    {
        var wastesToDelete = await _ctiDbContext.OperationWaste
            .Where(w => w.OrderOpLink == operation.OperationLink)
            .ToListAsync();

        _ctiDbContext.OperationWaste.RemoveRange(wastesToDelete);
        await _ctiDbContext.SaveChangesAsync();
    }    
}