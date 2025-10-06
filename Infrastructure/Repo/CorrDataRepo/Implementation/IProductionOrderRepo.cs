using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class ProductionOrderRepo : IProductionOrderRepo
{    

    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    public ProductionOrderRepo(CorrDataDbContext ctiDbContext, IMapper mapper)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
    }

    public async Task<List<ProductionOrderExportDto>> UpdateProductionOrderAsync(List<ProductionOrderExportDto> ProductionOrdersDto)
    {

        return null;

        
    }
}