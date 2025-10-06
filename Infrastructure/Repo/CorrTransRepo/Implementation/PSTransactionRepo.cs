using AutoMapper;
using corr.transact.dbcontext;
using corr.integration.common.exception;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.repo;

public class PSTransactionRepo : IPSTransactionRepo
{
    private readonly CorrTransactDbContext _dbContext;
    private readonly IMapper _mapper;
    private readonly ILogger<PSTransactionRepo> _logger;

    public PSTransactionRepo(CorrTransactDbContext dbContext, IMapper mapper, ILogger<PSTransactionRepo> logger)
    {
        _dbContext = dbContext;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<int>> GetTransactionIndexes(string transQuery)
    {
        var result = await _dbContext.PsTransaction
            .FromSqlRaw(transQuery)
            .AsNoTracking()
            .Select(x => x.TRANSACTIONINDEX)
            .ToListAsync();
            
        return result;
    }

    public async Task<bool> UpdateTransactionProcessed(int transactionIndex)
    {
        var txn = _dbContext.Database.BeginTransaction();
        try
        {
            var psTransaction = await _dbContext.PsTransaction
                .Where(x => x.TRANSACTIONINDEX == transactionIndex)
                .FirstOrDefaultAsync();

            if (psTransaction == null)
            {
                _logger.LogError("Transaction not found");
                throw new CorrIntgException(ErrorCode.TRANSACTION_NOT_FOUND, "Transaction not found");
            }

            psTransaction.PROCESSED = 1;
            await _dbContext.SaveChangesAsync();
            await txn.CommitAsync();
            _logger.LogInformation("Transaction with index {TransactionIndex} marked as processed", transactionIndex);
            return true;
        }
        catch (Exception ex)
        {
            await txn.RollbackAsync();
            _logger.LogError(ex, "Error occurred while updating PS Transaction. Rolling back the transaction. Error: {ErrorMessage}", ex.Message);
            throw new CorrIntgException(ErrorCode.FAILED_TO_UPDATE_PS_TRANSACTION, ex.Message);
        }
    }
    
    public async Task<bool> UpdateTransactionProcessed(List<int> transactionIndexes)
    {
        if (transactionIndexes == null || transactionIndexes.Count == 0)
        {
            _logger.LogError("Transaction indexes cannot be null or empty");
            throw new CorrIntgException(ErrorCode.TRANSACTION_NOT_FOUND, "Transaction indexes cannot be null or empty");
        }

        _logger.LogInformation("Updating PS Transactions with indexes: {TransactionIndexes}", string.Join(", ", transactionIndexes));
        var txn = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            var psTransactions = await _dbContext.PsTransaction
                .Where(x => transactionIndexes.Contains(x.TRANSACTIONINDEX))
                .ToListAsync();

            if (!psTransactions.Any())
            {
                throw new CorrIntgException(ErrorCode.TRANSACTION_NOT_FOUND, "Transaction not found");
            }

            psTransactions.ForEach(txn => txn.PROCESSED = 1);
            await _dbContext.SaveChangesAsync();
            await txn.CommitAsync();
            _logger.LogInformation("Transactions with indexes {TransactionIndexes} marked as processed", string.Join(", ", transactionIndexes));
            return true;
        }
        catch (Exception ex)
        {
            await txn.RollbackAsync();
            _logger.LogError(ex, "Error occurred while updating PS Transactions. Rolling back the transaction. Error: {ErrorMessage}", ex.Message);
            throw new CorrIntgException(ErrorCode.FAILED_TO_UPDATE_PS_TRANSACTION, ex.Message);
        }
    }
}