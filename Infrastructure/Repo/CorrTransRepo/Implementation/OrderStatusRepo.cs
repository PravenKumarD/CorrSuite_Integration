using AutoMapper;
using corr.integration.common.exception;
using corr.integration.common.model;
using corr.integration.domain;
using corr.transact.dbcontext;
using datamodel.Models;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.repo
{
    internal class OrderStatusRepo : IOrderStatusRepo
    {
        private readonly CorrTransactDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<OrderStatusRepo> _logger;

        private bool Validate(List<OrderStatusDto> orderStatusDto)
        {
            if (orderStatusDto == null || !orderStatusDto.Any())
            {
                _logger.LogError("OrderStatus data cannot be null or empty.");
                return false;
            }

            // Check for duplicate combinations of PLANTID, ORDERID, PARTID
            var duplicates = orderStatusDto
                .GroupBy(x => new { x.PLANTID, x.ORDERID, x.PARTID })
                .Where(g => g.Count() > 1)
                .Select(g => (g.Key.PLANTID ?? string.Empty, g.Key.ORDERID ?? string.Empty, g.Key.PARTID ?? string.Empty))
                .ToList();

            if (duplicates.Any())
            {
                _logger.LogError("Duplicate OrderStatus combinations found:");
                foreach (var dup in duplicates)
                {
                    _logger.LogError("PLANTID: {PlantId}, ORDERID: {OrderId}, PARTID: {PartId}", dup.Item1, dup.Item2, dup.Item3);
                }
                return false;
            }

            // Check if all TransactionType values are the same
            bool hasDifferentTransactionTypes = orderStatusDto
                .Select(x => x.TransactionType)
                .Distinct()
                .Count() > 1;
            if (hasDifferentTransactionTypes)
            {
                _logger.LogError("OrderStatus contains different TransactionTypes. All records must have the same TransactionType.");
                return false;
            }

            // Check if any TransactionType is not "Cancel", "Delete", "Hold", "Release", "PurchaseSheets", "Complete", "ReceiveSheets", "Split", "Assemble"
            var allowedTransactionTypes = new HashSet<string>
            {
                "Cancel", "Delete", "Hold", "Release", "PurchaseSheets", "Complete", "ReceiveSheets", "Split", "Assemble"
            };

            var invalidTransactionTypes = orderStatusDto
                .Where(x => !allowedTransactionTypes.Contains(x.TransactionType))
                .Select(x => x.TransactionType)
                .Distinct()
                .ToList();

            if (invalidTransactionTypes.Any())
            {
                _logger.LogError("OrderStatus contains invalid TransactionType(s): {Types}", string.Join(", ", invalidTransactionTypes));
                return false;
            }

            return true;
        }

        public OrderStatusRepo(CorrTransactDbContext context, IMapper mapper, ILogger<OrderStatusRepo> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponsePayload> SaveOrderStatusSet(List<OrderStatusDto> orderStatusDto)
        {
            if(!Validate(orderStatusDto))
            {
                _logger.LogError("Validation failed for OrderStatus data.");
                return RepoUtils.ReportRejected("genericerror", "Validation failed for OrderStatus data.", "");
            }

            var orderStatusTransType = orderStatusDto?.FirstOrDefault()?.TransactionType ?? "";
            var txn = _context.Database.BeginTransaction();
            try
            {

                List<OrderStatusSet> orderStatusSets = new List<OrderStatusSet>();
                List<int> transIds = new List<int>();
                foreach (var orderStatusItem in orderStatusDto)
                {
                    BusTransaction busTransaction = new BusTransaction()
                    {
                        EVENTDATETIME = DateTime.Now,
                        ACTION1 = RepoUtils.GetTransactionTypeToMESTransaction(orderStatusTransType, _logger),
                        EVENTTIME = DateTime.Now.ToString("HHmmss")
                    };
                    await _context.BusTransaction.AddAsync(busTransaction);
                    await _context.SaveChangesAsync();
                    transIds.Add(busTransaction.TRANSACTIONINDEX);

                    _logger.LogInformation("Saving Order Status records. TransactionIndex: {TransactionIndex}", busTransaction.TRANSACTIONINDEX);
                    var orderStatus = _mapper.Map<OrderStatusSet>(orderStatusItem);
                    orderStatus.TRANSACTIONINDEX = busTransaction.TRANSACTIONINDEX;
                    orderStatusSets.Add(orderStatus);
                    await _context.OrderStatusSet.AddAsync(orderStatus);
                }

                var validationErrors = RepoUtils.ValidateEntities(orderStatusSets);
                if (validationErrors.Any())
                {
                    await txn.RollbackAsync();
                    var error = "Validation errors occurred while saving OrderStatus data: {Errors}" + string.Join(", ", validationErrors);
                    _logger.LogError(error);
                    return RepoUtils.ReportRejected("genericerror", error, "");
                }

                await _context.SaveChangesAsync();
                var transactIdsString = string.Join(", ", transIds);
                _logger.LogInformation("Order Status data saved successfully with TransactionIndexes: {TransactionIndex}", transactIdsString);

                await txn.CommitAsync();
                _logger.LogInformation("Transaction committed successfully for {Count} Order Status records with TransactionIndexes: {TransactionIndex}", orderStatusDto?.Count, transactIdsString);

                return RepoUtils.ReportAccepted(transactIdsString);
            }
            catch (Exception ex)
            {
                await txn.RollbackAsync();
                _logger.LogError(ex, "Error occurred while saving order. Rolling back the transaction. Error: {ErrorMessage}", ex.Message);
                throw new CorrIntgException(ErrorCode.FAILED_TO_SAVE_ORDERSTATUS, ex.Message);
            }

        }
    }
    
    
}
