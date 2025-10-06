using AutoMapper;
using corr.integration.common.exception;
using corr.integration.common.model;
using corr.integration.domain;
using corr.transact.dbcontext;
using datamodel.Models;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.repo
{
    public class InkColorDefRepo : IInkColorDefRepo
    {
        private readonly CorrTransactDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<InkColorDefRepo> _logger;

        private bool Validate(List<InkColorDefTranDto> inkColorDefTranDto)
        {
            if (inkColorDefTranDto == null || !inkColorDefTranDto.Any())
            {
                _logger.LogError("InkColorDef data cannot be null or empty.");
                return false;
            }

            // Check for duplicate combinations of PLANTID and PLANTCOLORCODE
            var duplicates = inkColorDefTranDto
                .GroupBy(x => new { x.PLANTID, x.PLANTCOLORCODE })
                .Where(g => g.Count() > 1)
                .Select(g => (g.Key.PLANTID ?? string.Empty, g.Key.PLANTCOLORCODE ?? string.Empty))
                .ToList();

            if (duplicates.Any())
            {
                _logger.LogError("Duplicate InkColorDef combinations found:");
                foreach (var dup in duplicates)
                {
                    _logger.LogError("PLANTID: {PlantId}, PLANTCOLORCODE: {InkColorId}", dup.Item1, dup.Item2);
                }
                return false;
            }

            // Check if all TransactionType values are the same
            bool hasDifferentTransactionTypes = inkColorDefTranDto
                .Select(x => x.TransactionType)
                .Distinct()
                .Count() > 1;
            if (hasDifferentTransactionTypes)
            {
                _logger.LogError("InkColorDef contains different TransactionTypes. All records must have the same TransactionType.");
                return false;
            }

            // Check if any TransactionType is not "Create" or "Delete"
            var invalidTransactionTypes = inkColorDefTranDto
                .Where(x => x.TransactionType != "Create" && x.TransactionType != "Delete")
                .Select(x => x.TransactionType)
                .Distinct()
                .ToList();

            if (invalidTransactionTypes.Any())
            {
                _logger.LogError("InkColorDef contains invalid TransactionType(s): {Types}", string.Join(", ", invalidTransactionTypes));
                return false;
            }

            return true;
        }

        public InkColorDefRepo(CorrTransactDbContext context, IMapper mapper, ILogger<InkColorDefRepo> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponsePayload> SaveInkColorDefImport(List<InkColorDefTranDto> inkColorDefTranDto)
        {
            if (!Validate(inkColorDefTranDto))
            {
                _logger.LogError("Validation failed for InkColorDef data.");
                return RepoUtils.ReportRejected("genericerror", "Validation failed for InkColorDef data.", "");
            }

            var txn = _context.Database.BeginTransaction();
            try
            {
                var _inkColorTransType = inkColorDefTranDto?.FirstOrDefault()?.TransactionType == TransactionType.CREATE_INK ? TransactionType.CREATE_INK_COLOR_DEF : TransactionType.DELETE_INK_COLOR_DEF;

                BusTransaction busTransaction = new BusTransaction()
                {
                    EVENTDATETIME = DateTime.Now,
                    ACTION1 = _inkColorTransType,
                    EVENTTIME = DateTime.Now.ToString("HHmmss")
                };
                await _context.BusTransaction.AddAsync(busTransaction);
                await _context.SaveChangesAsync();
                _logger.LogInformation("BusTransaction saved. TransactionIndex: {TransactionIndex}", busTransaction.TRANSACTIONINDEX);

                _logger.LogInformation("Saving {Count} InkColorDef records. TransactionIndex: {TransactionIndex}", inkColorDefTranDto?.Count, busTransaction.TRANSACTIONINDEX);
                List<InkColorDefTran> inkColorDefTrans = new List<InkColorDefTran>();
                await Task.WhenAll(
                inkColorDefTranDto.Select(async inkColorDef =>
                {
                    inkColorDef.TRANSACTIONINDEX = busTransaction.TRANSACTIONINDEX;
                    InkColorDefTran inkColorDefTran = _mapper.Map<InkColorDefTran>(inkColorDef);
                    inkColorDefTrans.Add(inkColorDefTran);
                    await _context.InkColorDefTran.AddAsync(inkColorDefTran);
                }) 
                );

                var validationErrors = RepoUtils.ValidateEntities(inkColorDefTrans);
                if (validationErrors.Any())
                {
                    await txn.RollbackAsync();
                    var error = "Validation errors occurred while saving InkColorDef: " + string.Join(", ", validationErrors);
                    _logger.LogError(error);
                    return RepoUtils.ReportRejected("genericerror", error, "");
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("InkColorDef data saved successfully with TransactionIndex: {TransactionIndex}", busTransaction.TRANSACTIONINDEX);

                await txn.CommitAsync();
                _logger.LogInformation("Transaction committed successfully for {Count} InkColorDef records with TransactionIndex: {TransactionIndex}", inkColorDefTranDto?.Count, busTransaction.TRANSACTIONINDEX);

                return RepoUtils.ReportAccepted(busTransaction.TRANSACTIONINDEX.ToString());
            }
            catch (Exception ex)
            {
                await txn.RollbackAsync();
                _logger.LogError(ex, "Error occurred while saving InkColorDef. Rolling back the transaction. Error: {ErrorMessage}", ex.Message);
                throw new CorrIntgException(ErrorCode.FAILED_TO_SAVE_INK_COLOR_DEF, ex.Message);
            }
           
        }
    }
}