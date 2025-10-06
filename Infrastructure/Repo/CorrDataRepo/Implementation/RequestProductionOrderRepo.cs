using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.ctidb.model;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;
using corr.integration.common.exception;

namespace corr.integration.infrastructure.ctidbrepo;

public class RequestProductionOrderRepo : IRequestProductionOrderRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly ITransactRepo _transactRepo;
    private readonly IMapper _mapper;
    public RequestProductionOrderRepo(CorrDataDbContext ctiDbContext, IMapper mapper, ITransactRepo transactRepo)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
        _transactRepo = transactRepo;
    }

    public async Task<List<RequestProductionOrderDto>> RequestProductionOrderAsync(List<RequestProductionOrderDto> requestProductionOrderDto)
    {
        var _requestProductionOrderDto = new List<RequestProductionOrderDto>();
        
        foreach (var _ReqPO in requestProductionOrderDto)
        {
            var _Order = await _ctiDbContext.Orders.Where(x => x.OrderId == _ReqPO.OrderID).FirstOrDefaultAsync();
            if (_Order == null)
            {
                throw new CorrIntgBizException($"Order with ID {_ReqPO.OrderID} not found in the database.");
            }
            await _transactRepo.OrderModified(TransactionConstant.TRX_OrderModified, _Order.OrderId, _Order.PartId, _Order.PlantLink, _Order.OrderLink, _Order.OrderSplitNumber ?? 0);
            _requestProductionOrderDto.Add(_ReqPO);
        }
        await _ctiDbContext.SaveChangesAsync();
        return _requestProductionOrderDto;
    }
}