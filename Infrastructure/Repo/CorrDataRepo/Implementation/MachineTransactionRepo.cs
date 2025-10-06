using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.ctidb.model;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;
using corr.integration.common.exception;
using Microsoft.Extensions.Logging;

namespace corr.integration.infrastructure.ctidbrepo;
public class MachineTransactionRepo : IMachineTransactionRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMachineSetupRepo _machineSetupRepo;
    private readonly IMachineRunRepo _machineRunRepo;
    private readonly IMachineDowntimeRepo _machineDowntimeRepo;
    private readonly IMachineIdleRepo _machineIdleRepo;
    private readonly IMapper _mapper;
    private readonly ILogger<MachineTransactionRepo> _logger;
    public MachineTransactionRepo(CorrDataDbContext ctiDbContext, IMapper mapper, IMachineSetupRepo machineSetupRepo, IMachineRunRepo machineRunRepo,
        IMachineDowntimeRepo machineDowntimeRepo, IMachineIdleRepo machineIdleRepo, ILogger<MachineTransactionRepo> logger)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
        _machineSetupRepo = machineSetupRepo;
        _machineRunRepo = machineRunRepo;
        _machineDowntimeRepo = machineDowntimeRepo;
        _machineIdleRepo = machineIdleRepo;
        _logger = logger;
    }   

    public async Task<List<MachineTransactionDto>> CreateOrUpdateMachineTransaction(List<MachineTransactionDto> _MachineTransactionsDto) 
    {
        _logger.LogInformation($"Entering Create/Update Machine Transaction for : {_MachineTransactionsDto.Count} txns");

        var _MachineTransactionUpdatedDto = new List<MachineTransactionDto>();
        foreach (var _MachineTransactionDto in _MachineTransactionsDto)
        {
            // Validate the basic machine transaction command
            var (machine, order, operation) = await ValidateMachineTransaction(_MachineTransactionDto);
            _logger.LogInformation($"Validation completed for Machine Transaction with machine summaryID : {_MachineTransactionDto.MachineSummaryId}");
            if (machine == null || order == null || operation == null)
            {
                //throw new CorrIntgBizException("Machine, Order or Operation cannot be null.");
            }
            if (_MachineTransactionDto.DmiCategory == Constant.MachineIdleCommand)
            {
                await _machineIdleRepo.HandleMachineIdleCommand(_MachineTransactionDto, machine, operation);
            }
            else if (_MachineTransactionDto.DmiCategory == Constant.MachineSetupCommand)
            {
                await _machineSetupRepo.HandleJobSetupCommand(_MachineTransactionDto, machine, operation);
            }
            else if (_MachineTransactionDto.DmiCategory == Constant.MachineRunCommand)
            {
                await _machineRunRepo.HandleJobRunCommand(_MachineTransactionDto, machine, operation);
            }
            else if (_MachineTransactionDto.DmiCategory == Constant.MachineDownCommand)
            {
                await _machineDowntimeRepo.HandleMachineDownTimeCommand(_MachineTransactionDto, machine, operation);
            }            
        }        
        await _ctiDbContext.SaveChangesAsync();
        _logger.LogInformation($"Exiting Create/Update Machine Transaction for : {_MachineTransactionsDto.Count} txns");
        return _MachineTransactionUpdatedDto;
    }

    public async Task<(Machine? machine, Order? order, Operation? operation)> ValidateMachineTransaction(MachineTransactionDto machineTransactionDto)
    {
        if (machineTransactionDto == null)
        {
            throw new CorrIntgBizException("MachineTransactionDto cannot be null.");
        }
        if (string.IsNullOrWhiteSpace(machineTransactionDto.MachineID))
        {
            throw new CorrIntgBizException("MachineID cannot be null or empty.");
        }
        var machine = await _ctiDbContext.Machines.Where(x => x.MachineID == machineTransactionDto.MachineID).FirstOrDefaultAsync();
        if (machine == null)
        {
            throw new CorrIntgBizException($"Machine with ID {machineTransactionDto.MachineID} not found.");
        }

        var order = await _ctiDbContext.Orders.Where(x => 
            x.OrderId == machineTransactionDto.OrderID && 
            (machineTransactionDto.PartID == "0" ? string.IsNullOrWhiteSpace(x.PartId) : x.PartId == machineTransactionDto.PartID) && 
            (machineTransactionDto.SplitNumber == 0 ? x.SplitNumber == null : x.SplitNumber == machineTransactionDto.SplitNumber)).FirstOrDefaultAsync();

        var orderLink = order?.OrderLink ?? 0;
        var operation = await _ctiDbContext.Operations.Where(x => 
            x.OrderLink == orderLink && 
            x.OperationNo == machineTransactionDto.OperationNo && 
            x.SplitNumber == machineTransactionDto.OPSplitNumber).FirstOrDefaultAsync();

        if (!(machineTransactionDto.DmiCategory == (int)AutoCountDmiCategory.Idle))
        {
            if (string.IsNullOrWhiteSpace(machineTransactionDto.OrderID))
            {
                throw new CorrIntgBizException("OrderID cannot be null or empty.");
            }
            if (order == null)
            {
                throw new CorrIntgBizException($"Order with ID {machineTransactionDto.OrderID}, {machineTransactionDto.PartID}, {machineTransactionDto.SplitNumber} not found.");
            }
            if (operation == null)
            {
                throw new CorrIntgBizException($"Operation with OrderLink {order.OrderLink}, OperationNo {machineTransactionDto.OperationNo}, SplitNumber {machineTransactionDto.OPSplitNumber} not found.");
            }              
            // Raise an exception if the operation is already completed
            if ((machineTransactionDto.DmiCategory == Constant.MachineSetupCommand || machineTransactionDto.DmiCategory == Constant.MachineRunCommand) &&
                (operation.OPState > DBConstants.LUISTATE_CURRENT))
            {
                throw new CorrIntgBizException($"Operation with OperationLink {operation.OperationLink} is already completed. Cannot update the production data");
            }             
        }
                 
       

        return (machine, order, operation);
    }

}