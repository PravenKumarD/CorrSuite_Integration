using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class SupplierRepo : ISupplierRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    public SupplierRepo(CorrDataDbContext ctiDbContext, IMapper mapper)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
    }

    public async Task<List<SupplierExportDto>> UpdateSupplierAsync(List<SupplierExportDto> SuppliersDto)
    {        

        foreach (var _SupplierDto in SuppliersDto)
        {
            var _Supplier = await _ctiDbContext.Suppliers.Where(x => (x.SupplierLink == _SupplierDto.SupplierLink)).FirstOrDefaultAsync();
            if (_Supplier is not null)
            {
                _Supplier.DataInt2305 = 1;
            }            
        }
        await _ctiDbContext.SaveChangesAsync();
        return SuppliersDto;
    }
}