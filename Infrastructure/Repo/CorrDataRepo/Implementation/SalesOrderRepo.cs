using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.context;
using corr.integration.ctidb.model;
using corr.integration.domain;
using corr.integration.infra.model;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class SalesOrderRepo : ISalesOrderRepo
{
    public enum HostTransferFlags : short
    {
        Default = 0,
        SentToAccountPkg = 1,
        ReadyToBeSentToEDI = 2,         //for EDI processing      
        Sent2EDI = 4,                   //for EDI processing   
        DoNotSend2EDI = 8,              //for EDI processing   
        Ready2BeSent2GoldenCorr = 16,   //for EDI processing   
        Sent2GoldenCorr = 32,           //for EDI processing   
        Acknowledged = 64,
        FailedToSend = 128
    }

    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    IntgDbContext _context;
    public SalesOrderRepo(CorrDataDbContext ctiDbContext, IMapper mapper, IntgDbContext context)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
        _context = context;
    }

    public async Task<List<SalesOrderDto>> UpdateSalesOrderAsync(List<SalesOrderDto> SalesOrdersDto)
    {        

        foreach (var salesOrderDto in SalesOrdersDto)
        {
            var _salesorder = await _ctiDbContext.Sales.Where(x => (x.SalesLink == salesOrderDto.SalesLink)).FirstOrDefaultAsync();
            if (_salesorder is not null)
            {
                _salesorder.DataInt2305 = 1;
            }            
        }
        await _ctiDbContext.SaveChangesAsync();        

        return SalesOrdersDto;
    }
}