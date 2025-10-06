using AutoMapper;
using corr.integration.domain;
using corr.transact.dbcontext;
using corr.integration.common.exception;
using datamodel.Models;
using corr.integration.common.model;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.core.repo;

public class BoardGradeRepo: IBoardGradeRepo
{
    private readonly CorrTransactDbContext _dbContext;
    private readonly IMapper _mapper;
    private readonly ILogger<BoardGradeRepo> _logger;

    private bool HasDuplicateBoardGradeCombinations(
        List<BoardGradeDto> boardGradeDto,
        out List<(string PLANTID, string GRADEID)> duplicates)
    {
        duplicates = boardGradeDto
            .GroupBy(x => new { x.PLANTID, x.GRADEID })
            .Where(g => g.Count() > 1)
            .Select(g => (g.Key.PLANTID ?? string.Empty, g.Key.GRADEID ?? string.Empty))
            .ToList();
        return duplicates.Any();
    }

    private bool Validate(List<BoardGradeDto> boardGradeDto)
    {
        if (boardGradeDto == null || !boardGradeDto.Any())
        {
            _logger.LogError("BoardGrade data cannot be null or empty.");
            return false;
        }

        if (HasDuplicateBoardGradeCombinations(boardGradeDto, out var duplicates))
        {
            _logger.LogError("Duplicate BoardGrade combinations found:");
            foreach (var dup in duplicates)
            {
                _logger.LogError("PLANTID: {PlantId}, GRADEID: {GradeId}", dup.PLANTID, dup.GRADEID);
            }
            return false;
        }

        bool hasDifferentTransactionTypes = boardGradeDto
        .Select(x => x.TransactionType)
        .Distinct()
        .Count() > 1;
        if (hasDifferentTransactionTypes)
        {
            _logger.LogError("BoardGrade contains different TransactionTypes. All records must have the same TransactionType.");
            return false;
        }

        // Check if any TransactionType is not "Create" or "Delete"
        var invalidTransactionTypes = boardGradeDto
            .Where(x => x.TransactionType != "Create" && x.TransactionType != "Delete")
            .Select(x => x.TransactionType)
            .Distinct()
            .ToList();

        if (invalidTransactionTypes.Any())
        {
            _logger.LogError("BoardGrade contains invalid TransactionType(s): {Types}", string.Join(", ", invalidTransactionTypes));
            return false;
        }

        return true;
    }

    public BoardGradeRepo(CorrTransactDbContext dbContext, IMapper mapper, ILogger<BoardGradeRepo> logger)
    {
        _dbContext = dbContext;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ResponsePayload> SaveBoardGrades(List<BoardGradeDto> boardGradeDto)
    {

        if (!Validate(boardGradeDto))
        {
            _logger.LogError("Validation failed for BoardGrade data. Aborting save operation.");
            return RepoUtils.ReportRejected("genericerror", "Validation failed for BoardGrade data. Aborting save operation", "");
        }

        var boardGradeTransType = boardGradeDto.FirstOrDefault()?.TransactionType == TransactionType.CREATE_BOARDGRADE ? 
            TransactionType.ADD_BOARDGRADE : TransactionType.DELETE_BOARDGRADE;

        var txn = _dbContext.Database.BeginTransaction();
        try
        {
            BusTransaction busTransaction = new BusTransaction()
            {
                EVENTDATETIME = DateTime.Now,
                ACTION1 = boardGradeTransType,
                EVENTTIME = DateTime.Now.ToString("HHmmss")
            };
            await _dbContext.BusTransaction.AddAsync(busTransaction);
            await _dbContext.SaveChangesAsync();
            _logger.LogInformation("BusTransaction saved. TransactionIndex: {TransactionIndex}", busTransaction.TRANSACTIONINDEX);

            _logger.LogInformation("Saving {Count} BoardGrade records. TransactionIndex: {TransactionIndex}", boardGradeDto?.Count, busTransaction.TRANSACTIONINDEX);
            List<BoardGrade> boardGrades = new List<BoardGrade>();
            await Task.WhenAll(boardGradeDto.Select(async x =>
            {
                x.TRANSACTIONINDEX = busTransaction.TRANSACTIONINDEX;
                BoardGrade entity = _mapper.Map<BoardGrade>(x);
                boardGrades.Add(entity);
                await _dbContext.BoardGrade.AddAsync(entity);
            }));

            var validationErrors = RepoUtils.ValidateEntities(boardGrades);
            if (validationErrors.Any())
            {
                await txn.RollbackAsync();
                var error = "Validation errors occurred while saving BoardGrade: " + string.Join(", ", validationErrors);
                _logger.LogError(error);
                return RepoUtils.ReportRejected("genericerror", error, "");
            }

            await _dbContext.SaveChangesAsync();
            _logger.LogInformation("BoardGrade data saved successfully with TransactionIndex: {TransactionIndex}", busTransaction.TRANSACTIONINDEX);

            await txn.CommitAsync();
            _logger.LogInformation("Transaction committed successfully for {Count} BoardGrade records with TransactionIndex: {TransactionIndex}", boardGradeDto?.Count, busTransaction.TRANSACTIONINDEX);

            return RepoUtils.ReportAccepted(busTransaction.TRANSACTIONINDEX.ToString());
        }
        catch(DbUpdateException dbEx)
        {
            await txn.RollbackAsync();
            _logger.LogError(dbEx, "Database update error occurred while saving BoardGrade. Rolling back the transaction. Error: {ErrorMessage}", dbEx.Message);
            throw new CorrIntgException(ErrorCode.FAILED_TO_GET_BOARD_GRADES, dbEx.Message);
        }
        catch (Exception ex)
        {
            await txn.RollbackAsync();
            _logger.LogError(ex, "Error occurred while saving BoardGrade. Rolling back the transaction. Error: {ErrorMessage}", ex.Message);
            throw new CorrIntgException(ErrorCode.FAILED_TO_GET_BOARD_GRADES, ex.Message);
        }
        
    }
}