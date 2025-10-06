using corr.integration.common.model;
using corr.transact.dbcontext;
using datamodel.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.repo
{
    public class ImportStatusRepo : IImportStatusRepo
    {
        private readonly CorrTransactDbContext _context;
        private  ILogger<ImportStatusRepo> _logger;

        public ImportStatusRepo(CorrTransactDbContext context, ILogger<ImportStatusRepo> logger)
        {
            _context = context;
            _logger = logger;
        }


        private ResponsePayload? GetResponse(OrderBridgeProcessLogs log)
        {

            if (log == null)
            {    
                return null;
            }

            var parts = (log.ErrorMsg ?? string.Empty)
                .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

            var errors = parts
                .Select(part => part.Split(new[] { '|' }, 3))
                .Select(seg => new ErrorModal
                {
                    field = "orderbridge",
                    errormessage = seg.ElementAtOrDefault(0) ?? string.Empty
                })
                .ToList();

            return new ResponsePayload
            {
                TransactionIndex = log?.TRANSACTIONINDEX?.ToString(),
                Status = log?.Status?.ToString(),
                error = errors
            };
        }
        
        public ResponsePayload? GetTransactionStatus(int? transactionIndex)
        {
            var tableExists = RepoUtils.IsTableExists("ORDER_BRIDGE_PROCESS_LOGS", _context.Database);
            if(! tableExists)
            {
                _logger.LogWarning("Table ORDER_BRIDGE_PROCESS_LOGS does not exist.");
                return null;
            }

            OrderBridgeProcessLogs? log = null;
            if ( _context.OrderBridgeProcessLogs
                .Where(s => s.TRANSACTIONINDEX == transactionIndex).Any())
            {
                _logger.LogInformation($"Fetching transaction status for TransactionIndex: {transactionIndex}");
                log = _context.OrderBridgeProcessLogs
                                .Where(s => s.TRANSACTIONINDEX == transactionIndex)
                                .FirstOrDefault();
                if (log.Status == 4)
                {
                    _logger.LogInformation($"Transaction {transactionIndex} is processed successfully Order Bridge.");
                }
                else
                {
                    _logger.LogError($"Transaction {transactionIndex} encountered an error. Error: {log.ErrorMsg}");
                }

                return GetResponse(log);
            }
            _logger.LogWarning($"Transaction {transactionIndex} is not yet processed or does not exist in ORDER_BRIDGE_PROCESS_LOGS.");
            return null;
        }
    }
}
