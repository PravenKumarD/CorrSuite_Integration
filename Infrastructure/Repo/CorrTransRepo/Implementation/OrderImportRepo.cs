using Microsoft.Data.SqlClient;
using AutoMapper;
using corr.integration.common.exception;
using corr.integration.common.model;
using corr.integration.domain;
using corr.transact.dbcontext;
using datamodel.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.repo
{
    public class OrderImportRepo : IOrderImportRepo
    {
        private readonly CorrTransactDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<OrderImportRepo> _logger;

        private bool Validate(OrderImportDto orderImportDto)
        {
            if (orderImportDto == null)
            {
                _logger.LogError("Order object cannot be null.");
                return false;
            }

            // Check for required TransactionType
            if (string.IsNullOrWhiteSpace(orderImportDto.TransactionType))
            {
                _logger.LogError("TransactionType is NULL or Empty. TransactionType is required for Order Import.");
                return false;
            }

            // Allowed TransactionType values
            var allowedTransactionTypes = new HashSet<string>
            {
                "Create", "Update"
            };

            if (!allowedTransactionTypes.Contains(orderImportDto.TransactionType))
            {
                _logger.LogError("Invalid TransactionType: {Type}", orderImportDto.TransactionType);
                return false;
            }

            return true;
        }

        public OrderImportRepo(CorrTransactDbContext context, IMapper mapper, ILogger<OrderImportRepo> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponsePayload> SaveOrderImport(OrderImportDto orderImportDto)
        {
            if (!Validate(orderImportDto))
            {
                _logger.LogError("Validation failed for Order.");
                return RepoUtils.ReportRejected("genericerror", "Validation failed for Order.", "");
            }
            int transactionIndex = 0;
            var txn = _context.Database.BeginTransaction();
            try
            {
                BusTransaction busTransaction = new BusTransaction()
                {
                    EVENTDATETIME = DateTime.Now,
                    ACTION1 = RepoUtils.GetTransactionTypeToMESTransaction(orderImportDto.TransactionType, _logger),
                    EVENTTIME = DateTime.Now.ToString("HHmmss")
                };

                await _context.BusTransaction.AddAsync(busTransaction);
                await _context.SaveChangesAsync();
                _logger.LogInformation("BusTransaction saved : {TransactionIndex}", busTransaction.TRANSACTIONINDEX);

                _logger.LogInformation("Saving Order with TransactionIndex: {TransactionIndex}", busTransaction.TRANSACTIONINDEX);
                transactionIndex = busTransaction.TRANSACTIONINDEX;
                // Map OrderImportDto to OrdersInfo
                var orderInfo = _mapper.Map<OrdersInfo>(orderImportDto.Info);
                _mapper.Map(orderImportDto, orderInfo);
                orderInfo.TRANSACTIONINDEX = transactionIndex;
                await _context.OrdersInfo.AddAsync(orderInfo);
                // Validate OrderInfo
                var validationErrors = RepoUtils.ValidateEntity(orderInfo);
                if (validationErrors.Count != 0)
                {
                    await txn.RollbackAsync();
                    var error = "Validation errors occurred while saving OrderInfo: " + string.Join(", ", validationErrors);
                    _logger.LogError(error);
                    return RepoUtils.ReportRejected("genericerror", error, "");
                }

                // Map OrderImportDto to Specs Info
                var specInfo = _mapper.Map<SpecsInfo>(orderImportDto.Spec);
                _mapper.Map(orderImportDto, specInfo);
                specInfo.TRANSACTIONINDEX = transactionIndex;
                await _context.SpecsInfo.AddAsync(specInfo);
                // Validate SpecsInfo
                validationErrors = RepoUtils.ValidateEntity(specInfo);
                if (validationErrors.Count != 0)
                {
                    await txn.RollbackAsync();
                    var error = "Validation errors occurred while saving SpecsInfo: " + string.Join(", ", validationErrors);
                    _logger.LogError(error);
                    return RepoUtils.ReportRejected("genericerror", error, "");
                }

                // Map OrderImportDto to CorrugatorOpInfo
                var corrOperation = _mapper.Map<CorrugatorOpInfo>(orderImportDto.CorrugatorOperations);
                corrOperation.TRANSACTIONINDEX = transactionIndex;
                await _context.CorrugatorOpInfo.AddAsync(corrOperation);
                // Validate CorrugatorOpInfo
                validationErrors = RepoUtils.ValidateEntity(corrOperation);
                if (validationErrors.Count != 0)
                {
                    await txn.RollbackAsync();
                    var error = "Validation errors occurred while saving CorrugatorOpInfo: " + string.Join(", ", validationErrors);
                    _logger.LogError(error);
                    return RepoUtils.ReportRejected("genericerror", error, "");
                }

                List<OperScoreInfo> operScores = new List<OperScoreInfo>();
                //For CorrugatorOperations, OperationIndex is 10
                orderImportDto?.CorrugatorOperations?.Scores?.ForEach(async score =>
                {
                    var corrOpScore = _mapper.Map<OperScoreInfo>(score);
                    corrOpScore.TRANSACTIONINDEX = transactionIndex;
                    corrOpScore.OPERATIONINDEX = 10; // Corrugator operation index is set to 10
                    operScores.Add(corrOpScore);
                    await _context.OperScoreInfo.AddAsync(corrOpScore);
                });
                // Validate OperScoreInfo
                validationErrors = RepoUtils.ValidateEntities(operScores);
                if (validationErrors.Count != 0)
                {
                    await txn.RollbackAsync();
                    var error = "Validation errors occurred while saving CorrugatorOpInfo Scores: " + string.Join(", ", validationErrors);
                    _logger.LogError(error);
                    return RepoUtils.ReportRejected("genericerror", error, "");
                }


                List<OperTearTapeInfo> operTearTapes = new List<OperTearTapeInfo>();
                orderImportDto?.CorrugatorOperations?.TearTapes?.ForEach(async corrOpTearTape =>
                {
                    var operTearTapeInfo = _mapper.Map<OperTearTapeInfo>(corrOpTearTape);
                    operTearTapeInfo.TRANSACTIONINDEX = transactionIndex;
                    operTearTapeInfo.OPERATIONINDEX = 10; // Corrugator operation index is set to 10
                    operTearTapes.Add(operTearTapeInfo);
                    await _context.OperTearTapeInfo.AddAsync(operTearTapeInfo);
                });
                // Validate OperTearTapeInfo
                validationErrors = RepoUtils.ValidateEntities(operTearTapes);
                if (validationErrors.Count != 0)
                {
                    await txn.RollbackAsync();
                    var error = "Validation errors occurred while saving CorrugatorOpInfo TearTapes: " + string.Join(", ", validationErrors);
                    _logger.LogError(error);
                    return RepoUtils.ReportRejected("genericerror", error, "");
                }


                List<OperProcessInfo> operProcessInfos = new List<OperProcessInfo>();
                orderImportDto?.CorrugatorOperations?.AddonCodes?.ForEach(async corrOpAddon =>
                {
                    var corrOpAddonInfo = _mapper.Map<OperProcessInfo>(corrOpAddon);
                    corrOpAddonInfo.TRANSACTIONINDEX = transactionIndex;
                    corrOpAddonInfo.OPERATIONINDEX = 10; // Corrugator operation index is set to 10
                    operProcessInfos.Add(corrOpAddonInfo);
                    await _context.OperProcessInfo.AddAsync(corrOpAddonInfo);
                });
                // Validate OperProcessInfo
                validationErrors = RepoUtils.ValidateEntities(operProcessInfos);
                if (validationErrors.Count != 0)
                {
                    await txn.RollbackAsync();
                    var error = "Validation errors occurred while saving CorrugatorOpInfo AddonCodes: " + string.Join(", ", validationErrors);
                    _logger.LogError(error);
                    return RepoUtils.ReportRejected("genericerror", error, "");
                }


                if (orderImportDto?.ConvertingOperations != null)
                {
                    foreach (var convertingOp in orderImportDto?.ConvertingOperations)
                    {
                        // Map OrderImportDto to ConvertingOpInfo
                        var convertingOpInfo = _mapper.Map<ConvertingOpInfo>(convertingOp);
                        convertingOpInfo.TRANSACTIONINDEX = transactionIndex;
                        await _context.ConvertingOpInfo.AddAsync(convertingOpInfo);
                        // Validate ConvertingOpInfo
                        validationErrors = RepoUtils.ValidateEntity(convertingOpInfo);
                        if (validationErrors.Count != 0)
                        {
                            await txn.RollbackAsync();
                            var error = "Validation errors occurred while saving ConvertingOpInfo: " + string.Join(", ", validationErrors);
                            _logger.LogError(error);
                            return RepoUtils.ReportRejected("genericerror", error, "");
                        }

                        List<OperScoreInfo> convertingOpScores = new List<OperScoreInfo>();
                        // Map scores for each converting operation
                        convertingOp.Scores?.ForEach(async score =>
                        {
                            var convertingOpScore = _mapper.Map<OperScoreInfo>(score);
                            convertingOpScore.TRANSACTIONINDEX = transactionIndex;
                            convertingOpScore.OPERATIONINDEX = convertingOpInfo.OPERATIONNO;
                            convertingOpScores.Add(convertingOpScore);
                            await _context.OperScoreInfo.AddAsync(convertingOpScore);
                        });

                        validationErrors = RepoUtils.ValidateEntities(convertingOpScores);
                        if (validationErrors.Count != 0)
                        {
                            await txn.RollbackAsync();
                            var error = "Validation errors occurred while saving ConvertingOpInfo Scores: " + string.Join(", ", validationErrors);
                            _logger.LogError(error);
                            return RepoUtils.ReportRejected("genericerror", error, "");
                        }


                        // Map addon codes for each converting operation
                        List<OperProcessInfo> convertingOpAddons = new List<OperProcessInfo>();
                        convertingOp.AddonCodes?.ForEach(async addon =>
                        {
                            var convertingOpAddon = _mapper.Map<OperProcessInfo>(addon);
                            convertingOpAddon.TRANSACTIONINDEX = transactionIndex;
                            convertingOpAddon.OPERATIONINDEX = convertingOpInfo.OPERATIONNO;
                            convertingOpAddons.Add(convertingOpAddon);
                            await _context.OperProcessInfo.AddAsync(convertingOpAddon);
                        });
                        // Validate OperProcessInfo for converting operations
                        validationErrors = RepoUtils.ValidateEntities(convertingOpAddons);
                        if (validationErrors.Count != 0)
                        {
                            await txn.RollbackAsync();
                            var error = "Validation errors occurred while saving ConvertingOpInfo AddonCodes: " + string.Join(", ", validationErrors);
                            _logger.LogError(error);
                            return RepoUtils.ReportRejected("genericerror", error, "");
                        }

                    }
                }

                List<LoadFormInfo> loadForms = new List<LoadFormInfo>();
                // Map OrderImportDto to LoadForm
                if (orderImportDto?.LoadForm != null)
                {
                    var loadForm = _mapper.Map<LoadFormInfo>(orderImportDto?.LoadForm);
                    loadForm.TRANSACTIONINDEX = transactionIndex;
                    loadForms.Add(loadForm);
                    await _context.LoadFormInfo.AddAsync(loadForm);
                }
                // Validate LoadForm
                var loadFormValidationErrors = RepoUtils.ValidateEntity(loadForms);
                if (loadFormValidationErrors.Count != 0)
                {
                    await txn.RollbackAsync();
                    var error = "Validation errors occurred while saving LoadForm: " + string.Join(", ", loadFormValidationErrors);
                    _logger.LogError(error);
                    return RepoUtils.ReportRejected("genericerror", error, "");
                }


                await _context.SaveChangesAsync();
                _logger.LogInformation("Order with TransactionIndex: {TransactionIndex} saved successfully", busTransaction.TRANSACTIONINDEX);

                await txn.CommitAsync();
                _logger.LogInformation("Transaction committed successfully for TransactionIndex: {TransactionIndex}", busTransaction.TRANSACTIONINDEX);

                return RepoUtils.ReportAccepted(busTransaction.TRANSACTIONINDEX.ToString());
            }
            catch (DbUpdateException dbcontextEx)
            {
                await txn.RollbackAsync();
                var dbError = dbcontextEx.InnerException?.Message ?? dbcontextEx.Message;
                if (dbcontextEx.InnerException is SqlException sqlEx)
                {
                    var errorMessages = sqlEx.Errors
                        .Cast<SqlError>()
                        .Select(error => $"[{error.Number}] {error.Message}")
                        .ToList();
                    dbError = string.Join("; ", errorMessages);
                }

                _logger.LogError(dbcontextEx, $"Database update error occurred while saving order. Rolling back the transaction. Error: {dbError}");
                throw new CorrIntgException(ErrorCode.FAILED_TO_SAVE_ORDERINFO, $"Database update error occurred while saving order. Rolling back the transaction. Error: {dbError}");
            }
            catch (Exception ex)
            {
                await txn.RollbackAsync();
                _logger.LogError(ex, "Error occurred while saving order. Rolling back the transaction. Error: {ErrorMessage}", ex.Message);
                throw new CorrIntgException(ErrorCode.FAILED_TO_SAVE_ORDERINFO, ex.Message);
            }

        }
    }
}
