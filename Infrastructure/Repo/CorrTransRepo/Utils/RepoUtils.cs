using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using corr.integration.common.model;
using corr.integration.domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.repo
{
    public static class RepoUtils
    {

        public static bool IsTableExists(string tableName, DatabaseFacade databaseFacade)
        {
            var sql = $"SELECT CASE WHEN OBJECT_ID(N'dbo.{tableName}', 'U') IS NOT NULL THEN 1 ELSE 0 END AS Value";

            var exists = databaseFacade
                .SqlQuery<int>(FormattableStringFactory.Create(sql))
                .FirstOrDefault();

            return exists == 1;
        }

        public static ResponsePayload ReportAccepted(string transactionIndex)
        {
            return new ResponsePayload
            {
                Status = TransactionType.Accepted,
                TransactionIndex = transactionIndex
            };
        }

        public static ResponsePayload ReportRejected(string field, string errorMessage, string path)
        {
            ResponsePayload responsePayload = new ResponsePayload
            {
                Status = TransactionType.Rejected,
                error = new List<ErrorModal>()
            };

            responsePayload.error.Add(new ErrorModal
            {
                field = field,
                errormessage = errorMessage,
                path = path
            });

            return responsePayload;
        }

        
        public static List<string> ValidateEntities<T>(List<T> entities)
        {
            var errors = new List<string>();
            foreach (var entity in entities)
            {
                var entityErrors = ValidateEntity(entity);
                if (entityErrors.Count != 0)
                {
                    errors.AddRange(entityErrors);
                }
            }
            return errors;
        }

        public static List<string> ValidateEntity<T>(T entity)
        {
            var errors = new List<string>();

            if (entity == null)
            {
                errors.Add("Entity is null.");
                return errors;
            }

            var context = new ValidationContext(entity);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(entity, context, results, true);

            if (!isValid)
            {
                errors.AddRange(results.Select(r => r.ErrorMessage).Where(e => e != null)!);
            }

            return errors;
        }


        public static string GetTransactionTypeToMESTransaction(string? transactionType, ILogger logger)
        {
            switch (transactionType)
            {
                case "Cancel":
                    return TransactionType.CANCEL_ORDER;
                case "Delete":
                    return TransactionType.DELETE_ORDER;
                case "Hold":
                    return TransactionType.HOLD_ORDER;
                case "Release":
                    return TransactionType.RELEASE_HOLD_ORDER;
                case "PurchaseSheets":
                    return TransactionType.CONFIRM_SHEET_BOARD_PURCHASE;
                case "ReceiveSheets":
                    return TransactionType.SHEETBOARD_RECEIVED;
                case "Split":
                    return TransactionType.CHANGE_ORDER_SPLIT;
                case "Assemble":
                    return TransactionType.ASSEMBLY_ORDER;
                case "Complete":
                    return TransactionType.COMPLETE_ORDER;
                case "Create":
                    return TransactionType.ADD_ORDER;
                case "Update":
                    return TransactionType.CHANGE_ORDER_WITH_SPEC;
                default:
                    {
                        logger.LogError("Invalid transaction type: [{TransactionType}]", transactionType);
                        throw new ArgumentException($"Invalid transaction type: {transactionType}");
                    }
            }
        }
    }
}
