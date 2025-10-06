using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class ProductSpecRepo : IProductSpecRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    public ProductSpecRepo(CorrDataDbContext ctiDbContext, IMapper mapper)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
    }

    public async Task<List<ProductSpecDto>> UpdateProductSpecAsync(List<ProductSpecDto> ProductSpecsDto)
    {

        foreach (var _ProductSpecDto in ProductSpecsDto)
        {
            //get all productrevisions for the product
            var productRevisions = await _ctiDbContext.ProductRevisions
                .Where(x => x.ProductLink == _ProductSpecDto.ProductLink)
                .ToListAsync();
            if (productRevisions.Count != 0)
            {
                productRevisions.ForEach(x =>
                {
                    //Get deliveryspecs for the productrevision
                    var deliverySpecs = _ctiDbContext.DeliverySpecs
                        .Where(y => y.ProductRevisionLink == x.ProductRevisionLink)
                        .ToList();
                    deliverySpecs.ForEach(y =>
                    {
                        //get estimate
                        var estimates = _ctiDbContext.Estimates.
                            Where(z => z.DeliverySpecLink == y.DeliverySpecLink).ToList();
                        if (estimates != null)
                        {
                            estimates.ForEach(estimate =>
                            {
                                estimate.DataInt2303 = 1;                                
                            });                                                        
                        }    
                    });    
                });
            }

        }
        await _ctiDbContext.SaveChangesAsync();
        return ProductSpecsDto;
        
    }
}