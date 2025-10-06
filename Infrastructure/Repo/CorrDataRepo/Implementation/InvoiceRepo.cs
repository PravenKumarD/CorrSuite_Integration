using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class InvoiceRepo : IInvoiceRepo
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
    public InvoiceRepo(CorrDataDbContext ctiDbContext, IMapper mapper)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
    }

    public async Task<List<InvoiceDto>> UpdateInvoiceAsync(List<InvoiceDto> InvoicesDto)
    {
        //var _InvoicesDtos = new List<InvoiceDto>();

        foreach (var _InvoiceDto in InvoicesDto)
        {
            var _Invoice = await _ctiDbContext.Invoices.Where(x => (x.InvoiceLink == _InvoiceDto.InvoiceLink)).FirstOrDefaultAsync();
            if (_Invoice is not null)
            {
                _Invoice.HostTransferFlag = (short)HostTransferFlags.SentToAccountPkg;
            }
            //_InvoicesDtos.Add(_mapper.Map<InvoiceDto>(_Invoice));
        }
        await _ctiDbContext.SaveChangesAsync();
        return InvoicesDto;
    }
}