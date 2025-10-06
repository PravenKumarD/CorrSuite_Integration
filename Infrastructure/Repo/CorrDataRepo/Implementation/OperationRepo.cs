using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;
using corr.integration.ctidb.model;
using corr.integration.infrastructure.helpers;

namespace corr.integration.infrastructure.ctidbrepo;

public class OperationRepo : IOperationRepo
{
    private readonly CorrDataDbContext _ctiDbContext;
    private readonly IMapper _mapper;
    private readonly ILineUpChangesRepo _lineUpChangesRepo;
    public OperationRepo(CorrDataDbContext ctiDbContext, IMapper mapper, ILineUpChangesRepo lineUpChangesRepo)
    {
        _ctiDbContext = ctiDbContext;
        _mapper = mapper;
        _lineUpChangesRepo = lineUpChangesRepo;
    }

    public async Task<Operation> SplitOperationAsync(Operation Sourceoperation, Machine machine)
    {
        var remainingPieces = (Sourceoperation.FPiecesplannedin ?? 0) - ((Sourceoperation.FPiecesGoodout ?? 0) / (Sourceoperation?.NumberOut ?? 1));
        var splitOperation = await CloneOperation(Sourceoperation);
        splitOperation.FPiecesplannedin = remainingPieces;
        var afterHistoryLineup = await _lineUpChangesRepo.GetAfterHistoryLineup(machine);
        splitOperation.OPLineupIndex = afterHistoryLineup.Max(op => op.OPLineupIndex) + 1;
        await _ctiDbContext.Operations.AddAsync(splitOperation);
        return splitOperation;
    }

    internal async Task<Operation> CloneOperation(Operation Sourceoperation)
    {
        // Deep copy all properties from the existing operation to the new one
        var newOperation = new Operation();
        foreach (var prop in typeof(Operation).GetProperties())
        {
            if (prop.CanWrite)
            {
                prop.SetValue(newOperation, prop.GetValue(Sourceoperation));
            }
        }
        newOperation.OperationLink = await MachineTransactionHelper.GetGeneratedIdAsync("OPERATION_GEN", _ctiDbContext);
        newOperation.OPState = 0;
        newOperation.OPStatus = 0;
        newOperation.FPiecesCountedAdjustmentin = 0;
        newOperation.FPiecesGoodout = 0;
        newOperation.OPSetupStartDateTime = null;
        newOperation.OPSetupStopDateTime = null;
        newOperation.OPRunStartDateTime = null;
        newOperation.OPRunStopDateTime = null;
        newOperation.OPUploaded = 0;
        newOperation.WarehouseReceiptOrderID = null;
        newOperation.FPiecesplannedin = 0;
        newOperation.FPiecesPreWaste = 0;
        newOperation.FPiecesWasteout = 0;
        newOperation.FPiecesCountedin = 0;
        newOperation.FPiecesavailablein = 0;
        newOperation.SplitNumber++;
        return newOperation;
    } 

    public async Task<Operation?> GetOperationForMachineSummaryAsync(string machineSummaryId)
    {
        var operation = await _ctiDbContext.Operations
            .FirstOrDefaultAsync(op => op.DataStr2315 == machineSummaryId);

        return operation;
    }    

}