using AutoMapper;
using corr.integration.common.exception;
using corr.integration.common.model;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using corr.transact.dbcontext;
using datamodel.Models;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.repo;

public class PaperGradeInfoRepo: IPaperGradeInfoRepo
{
    private readonly CorrTransactDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<PaperGradeInfoRepo> _logger;

    private bool Validate(List<PaperGradeInfoDto> paperGradeInfoDto)
    {
        if (paperGradeInfoDto == null || !paperGradeInfoDto.Any())
        {
            _logger.LogError("PaperGradeInfo data cannot be null or empty.");
            return false;
        }

        // Check for duplicate combinations of PLANTID and PAPERGRADEID
        var duplicates = paperGradeInfoDto
            .GroupBy(x => new { x.PLANTID, x.PAPERGRADEID })
            .Where(g => g.Count() > 1)
            .Select(g => (g.Key.PLANTID ?? string.Empty, g.Key.PAPERGRADEID ?? string.Empty))
            .ToList();

        if (duplicates.Any())
        {
            _logger.LogError("Duplicate PaperGradeInfo combinations found:");
                foreach (var dup in duplicates)
                {
                    _logger.LogError("PLANTID: {PlantId}, PAPERGRADEID: {PaperGradeId}", dup.Item1, dup.Item2);
                    return false;
                }
            return false;
        }

        // Check if all TransactionType values are the same
        bool hasDifferentTransactionTypes = paperGradeInfoDto
            .Select(x => x.TransactionType)
            .Distinct()
            .Count() > 1;
        if (hasDifferentTransactionTypes)
        {
            _logger.LogError("PaperGradeInfo contains different TransactionTypes. All records must have the same TransactionType.");
            return false;
        }

        // Check if any TransactionType is not "Create"
        var invalidTransactionTypes = paperGradeInfoDto
            .Where(x => x.TransactionType != "Create")
            .Select(x => x.TransactionType)
            .Distinct()
            .ToList();

        if (invalidTransactionTypes.Any())
        {
            _logger.LogError("PaperGradeInfo contains invalid TransactionType(s): {Types}", string.Join(", ", invalidTransactionTypes));
            return false;
        }

        return true;
    }

    public PaperGradeInfoRepo(CorrTransactDbContext context, IMapper mapper, ILogger<PaperGradeInfoRepo> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ResponsePayload> SavePaperGradeInfo(List<PaperGradeInfoDto> paperGradeInfoDto)
    {
        if (!Validate(paperGradeInfoDto))
        {
            var error = "Validation failed for PaperGradeInfo data.";
            _logger.LogError(error);
            return RepoUtils.ReportRejected("genericerror", error, "");
        }

        var txn = _context.Database.BeginTransaction();
        try
        {
            BusTransaction busTransaction = new BusTransaction()
            {
                EVENTDATETIME = DateTime.Now,
                ACTION1 = TransactionType.PAPER_GRADE_INFO,
                EVENTTIME = DateTime.Now.ToString("HHmmss")
            };
            await _context.BusTransaction.AddAsync(busTransaction);
            await _context.SaveChangesAsync();
            _logger.LogInformation("BusTransaction saved. TransactionIndex: {TransactionIndex}", busTransaction.TRANSACTIONINDEX);

            _logger.LogInformation("Saving {Count} PaperGradeInfo records. TransactionIndex: {TransactionIndex}", paperGradeInfoDto?.Count, busTransaction.TRANSACTIONINDEX);
            List<PaperGradeInfo> paperGradeInfos = new List<PaperGradeInfo>();
            await Task.WhenAll(
                paperGradeInfoDto.Select(async paperGrade =>
                {
                    paperGrade.TRANSACTIONINDEX = busTransaction.TRANSACTIONINDEX;
                    PaperGradeInfo info = _mapper.Map<PaperGradeInfo>(paperGrade);
                    paperGradeInfos.Add(info);
                    await _context.PaperGradeInfo.AddAsync(info);
                })
            );

            var validationErrors = RepoUtils.ValidateEntities(paperGradeInfos);
            if (validationErrors.Any())
            {
                await txn.RollbackAsync();
                var error = "Validation errors occurred while saving PaperGradeInfo: " + string.Join(", ", validationErrors);
                _logger.LogError(error);
                return RepoUtils.ReportRejected("genericerror", error, "");
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("PaperGradeInfo data saved successfully with TransactionIndex: {TransactionIndex}", busTransaction.TRANSACTIONINDEX);

            await txn.CommitAsync();
            _logger.LogInformation("Transaction committed successfully for {Count} PaperGradeInfo records with TransactionIndex: {TransactionIndex}", paperGradeInfoDto?.Count, busTransaction.TRANSACTIONINDEX);

            return RepoUtils.ReportAccepted(busTransaction.TRANSACTIONINDEX.ToString());
        }
        catch (Exception ex)
        {
            await txn.RollbackAsync();
            _logger.LogError(ex, "Error occurred while saving PaperGradeInfo. Rolling back the transaction. Error: {ErrorMessage}", ex.Message);
            throw new CorrIntgException(ErrorCode.FAILED_TO_SAVE_PAPER_GRADE_INFO, ex.Message);
        }
    }
}