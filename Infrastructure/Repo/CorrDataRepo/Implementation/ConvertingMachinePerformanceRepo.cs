using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.ctidb.model;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;
using corr.integration.common.exception;
using Microsoft.Extensions.Logging;

namespace corr.integration.infrastructure.ctidbrepo;

public class ConvertingMachinePerformanceRepo : IConvertingMachinePerformanceRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    private readonly ILogger<ConvertingMachinePerformanceRepo> _logger;
    public ConvertingMachinePerformanceRepo(CorrDataDbContext ctiDbContext, IMapper mapper, ILogger<ConvertingMachinePerformanceRepo> logger)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
        _logger = logger;
    }
    public async Task<List<ConvertingMachinePerformanceDto>> CreateOrUpdateMachineProgressTxn(List<ConvertingMachinePerformanceDto> ConvertingMachinePerformancesDto)
    {
        var _ConvertingMachinePerformancesDto = new List<ConvertingMachinePerformanceDto>();

        foreach (var ConvertingMachinePerformanceDto in ConvertingMachinePerformancesDto)
        {

            var _ConvertingMachinePerformance = new ConvertingMachinePerformance();

            var machine = await _ctiDbContext.Machines.Where(x => x.MachineID == ConvertingMachinePerformanceDto.MachineID).FirstOrDefaultAsync();
            if (machine == null)
            {
                throw new CorrIntgBizException($"Machine with ID {ConvertingMachinePerformanceDto.MachineID} not found.");
            }

            var order = await _ctiDbContext.Orders.Where(x =>
            x.OrderId == ConvertingMachinePerformanceDto.OrderID &&
            (ConvertingMachinePerformanceDto.PartID == "0" ? string.IsNullOrWhiteSpace(x.PartId) : x.PartId == ConvertingMachinePerformanceDto.PartID) &&
            (ConvertingMachinePerformanceDto.SplitNumber == 0 ? x.SplitNumber == null : x.SplitNumber == ConvertingMachinePerformanceDto.SplitNumber)).FirstOrDefaultAsync();
            if (order == null)
            {
                throw new CorrIntgBizException($"Order with ID {ConvertingMachinePerformanceDto.OrderID}, {ConvertingMachinePerformanceDto.PartID}, {ConvertingMachinePerformanceDto.SplitNumber} not found.");
            }

            var operation = await _ctiDbContext.Operations.Where(x =>
            x.OrderLink == order.OrderLink &&
            x.OperationNo == ConvertingMachinePerformanceDto.OperationNo &&
            x.SplitNumber == ConvertingMachinePerformanceDto.OPSplitNumber).FirstOrDefaultAsync();
            if (operation == null)
            {
                throw new CorrIntgBizException($"Operation with OrderLink {order.OrderLink}, OperationNo {ConvertingMachinePerformanceDto.OperationNo}, SplitNumber {ConvertingMachinePerformanceDto.OPSplitNumber} not found.");
            }
            else if (operation.OPState > DBConstants.LUISTATE_CURRENT)
            {
                throw new CorrIntgBizException($"Operation with OrderLink {order.OrderLink}, OperationNo {ConvertingMachinePerformanceDto.OperationNo}, SplitNumber {ConvertingMachinePerformanceDto.OPSplitNumber} is already completed. Cannot update the production data");
            }
            else
            {
                operation.FPiecesGoodout = ConvertingMachinePerformanceDto.GoodCount ?? 0;
                operation.FPiecesCountedin = ConvertingMachinePerformanceDto.TotalCount ?? 0;
                operation.FPiecesWasteout = (operation.NumberOut * ConvertingMachinePerformanceDto.TotalCount / (operation.FNumberin == 0 ? 1 : operation.FNumberin)) - ConvertingMachinePerformanceDto.GoodCount ?? 0;
                _logger.LogInformation($"Update machine progress for machine id: {machine.MachineID} - operation: {operation.OperationLink} - updated with FPiecesCountedin - {operation.FPiecesCountedin ?? 0}, FPiecesGoodout - {operation.FPiecesGoodout ?? 0}, PiecesWasteout - {operation.FPiecesWasteout ?? 0}");
            }

            _ConvertingMachinePerformance.ConvertingMachinePerformanceLink = _ctiDbContext.ConvertingMachinePerformances.OrderByDescending(x => x.ConvertingMachinePerformanceLink).FirstOrDefault()?.ConvertingMachinePerformanceLink + 1 ?? 1;
            _ConvertingMachinePerformance.MachineLink = machine.Arealink;
            _ConvertingMachinePerformance.OperationLink = operation.OperationLink;
            _ConvertingMachinePerformance.PiecesCounted = ConvertingMachinePerformanceDto.TotalCount ?? 0;
            _ConvertingMachinePerformance.Speed = ConvertingMachinePerformanceDto.Speed;
            _ConvertingMachinePerformance.EventDateTime = ConvertingMachinePerformanceDto.EventDateTime;
            await _ctiDbContext.ConvertingMachinePerformances.AddAsync(_ConvertingMachinePerformance);
            _ConvertingMachinePerformancesDto.Add(_mapper.Map<ConvertingMachinePerformanceDto>(_ConvertingMachinePerformance));
            _logger.LogInformation($"New ConvertingMachinePerformance record created sucessfully in - MachineLink: {machine.Arealink} - for operationlink: {operation.OperationLink} - with PiecesCounted : {ConvertingMachinePerformanceDto.TotalCount ?? 0}");

        }
        await _ctiDbContext.SaveChangesAsync();
        return _ConvertingMachinePerformancesDto;
    }

    public async Task<List<ConvertingMachinePerformanceDto>> CreateOrUpdateMachineTransactTxn(List<ConvertingMachinePerformanceDto> ConvertingMachinePerformancesDto)    
    {
        var _ConvertingMachinePerformancesDto = new List<ConvertingMachinePerformanceDto>();

        foreach (var ConvertingMachinePerformanceDto in ConvertingMachinePerformancesDto)
        {

            var _ConvertingMachinePerformance = new ConvertingMachinePerformance();

            var machine = await _ctiDbContext.Machines.Where(x => x.MachineID == ConvertingMachinePerformanceDto.MachineID).FirstOrDefaultAsync();
            if (machine == null)
            {
                throw new CorrIntgBizException($"Machine with ID {ConvertingMachinePerformanceDto.MachineID} not found.");
            }

            var order = await _ctiDbContext.Orders.Where(x =>
            x.OrderId == ConvertingMachinePerformanceDto.OrderID &&
            (ConvertingMachinePerformanceDto.PartID == "0" ? string.IsNullOrWhiteSpace(x.PartId) : x.PartId == ConvertingMachinePerformanceDto.PartID) &&
            (ConvertingMachinePerformanceDto.SplitNumber == 0 ? x.SplitNumber == null : x.SplitNumber == ConvertingMachinePerformanceDto.SplitNumber)).FirstOrDefaultAsync();
            if (order == null)
            {
                throw new CorrIntgBizException($"Order with ID {ConvertingMachinePerformanceDto.OrderID}, {ConvertingMachinePerformanceDto.PartID}, {ConvertingMachinePerformanceDto.SplitNumber} not found.");
            }

            var operation = await _ctiDbContext.Operations.Where(x =>
            x.OrderLink == order.OrderLink &&
            x.OperationNo == ConvertingMachinePerformanceDto.OperationNo &&
            x.SplitNumber == ConvertingMachinePerformanceDto.OPSplitNumber).FirstOrDefaultAsync();
            if (operation == null)
            {
                throw new CorrIntgBizException($"Operation with OrderLink {order.OrderLink}, OperationNo {ConvertingMachinePerformanceDto.OperationNo}, SplitNumber {ConvertingMachinePerformanceDto.OPSplitNumber} not found.");
            }

            _ConvertingMachinePerformance.ConvertingMachinePerformanceLink = _ctiDbContext.ConvertingMachinePerformances.OrderByDescending(x => x.ConvertingMachinePerformanceLink).FirstOrDefault()?.ConvertingMachinePerformanceLink + 1 ?? 1;
            _ConvertingMachinePerformance.MachineLink = machine.Arealink;
            _ConvertingMachinePerformance.OperationLink = operation.OperationLink;
            _ConvertingMachinePerformance.PiecesCounted = ConvertingMachinePerformanceDto.PiecesCountedIn ?? 0;
            _ConvertingMachinePerformance.Speed = ConvertingMachinePerformanceDto.Speed;
            _ConvertingMachinePerformance.EventDateTime = ConvertingMachinePerformanceDto.EventDateTime;
            _ConvertingMachinePerformance.DataInt2301 = ConvertingMachinePerformanceDto.DataInt2301;
            _ConvertingMachinePerformance.DataInt2302 = ConvertingMachinePerformanceDto.DataInt2302;
            _ConvertingMachinePerformance.DataInt2303 = ConvertingMachinePerformanceDto.DataInt2303;
            _ConvertingMachinePerformance.DataInt2304 = ConvertingMachinePerformanceDto.DataInt2304;
            await _ctiDbContext.ConvertingMachinePerformances.AddAsync(_ConvertingMachinePerformance);
            _ConvertingMachinePerformancesDto.Add(_mapper.Map<ConvertingMachinePerformanceDto>(_ConvertingMachinePerformance));
            _logger.LogInformation($"New Machine shift event happened for OperationLink : {operation.OperationLink} - with PiecesCountedIn : {ConvertingMachinePerformanceDto.PiecesCountedIn}, PiecesGoodOut: {ConvertingMachinePerformanceDto.DataInt2301 ?? 0}, PiecesWasteOut: {ConvertingMachinePerformanceDto.DataInt2302 ?? 0}, Shiftlink: {ConvertingMachinePerformanceDto.DataInt2303 ?? 0}");
            
        }
        await _ctiDbContext.SaveChangesAsync();
        return _ConvertingMachinePerformancesDto;
    }

}