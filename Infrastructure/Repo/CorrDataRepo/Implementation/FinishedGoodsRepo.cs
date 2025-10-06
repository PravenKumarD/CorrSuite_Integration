using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.context;
using corr.integration.ctidb.model;
using corr.integration.domain;
using corr.integration.infra.model;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class FinishedGoodsRepo : IFinishedGoodsRepo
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
    public FinishedGoodsRepo(CorrDataDbContext ctiDbContext, IMapper mapper, IntgDbContext context)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
        _context = context;
    }

    public async Task<List<DataTransactionDto>> UpdateFinishedGoodsAsync(List<DataTransactionDto> FinishedGoodssDto)
    {

        // try
        // {
        //     DbAppConfig settingRec =  await _context.AppConfig.Where(a => a.Key == "CorrSuiteIntg;ExportFinishedGoods").FirstOrDefaultAsync();
        //     if (settingRec == null)
        //     {
        //         // insert a record
        //         settingRec = new DbAppConfig();
        //         settingRec.Key = "CorrSuiteIntg;ExportFinishedGoods";                
        //         settingRec.CDate = DateTime.UtcNow;
                
        //         _context.AppConfig.Add(settingRec);
        //     }
        //     settingRec.Value = FinishedGoodssDto.Max(x => x.TransactionLink).ToString();            
        //     _context.SaveChanges();
        // }
        // catch (Exception ex)
        // {
        //     throw ex;
        // }        

         return FinishedGoodssDto;
    }

    public Task<List<FinishedGoodsDto>> UpdateFinishedGoodsAsync(List<FinishedGoodsDto> FinishedGoodssDto)
    {
        return Task.FromResult(FinishedGoodssDto);
    }
}