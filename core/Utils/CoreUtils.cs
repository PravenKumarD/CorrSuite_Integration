using corr.integration.common;
using corr.integration.common.model;
using corr.integration.core.repo;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
public static class CoreUtils
{

    public static (string, Dictionary<string, string>) GetQueries(
        EventListenerDto eventListener,
        EventListenerStatusDto eventListenerStatus,
        params string[] queryNames)
    {
        string transQuery = eventListener?.EventListenerConfig?.Data + 
            $" OFFSET {eventListenerStatus.Pointer} ROWS FETCH NEXT {eventListener?.BatchSize} ROWS ONLY";

        var queries = new Dictionary<string, string>();
        foreach (var name in queryNames)
        {
            var queryDto = eventListener?.EventListenerQueries?.FirstOrDefault(q => q?.Name == name);
            queries[name] = queryDto?.Query ?? string.Empty;
        }

        return (transQuery, queries);
    }

    public static async Task<bool> UpdateTransactionProcessed<T>(List<ExportData<T>> data, IPSTransactionRepo psTransactionRepo)
    where T : OrderHeaderDto
    {
        var transactionIndexes = data?
            .Select(x => x?.Data?.TRANSACTIONINDEX)
            .Where(transactionIndex => transactionIndex.HasValue)
            .Select(transactionIndex => transactionIndex.Value)
            .Distinct()
            .ToList();

        return await psTransactionRepo.UpdateTransactionProcessed(transactionIndexes);
    }

    public static async Task<bool> UpdateTransactionProcessed(string transQuery, IPSTransactionRepo psTransactionRepo)
    {
        var transactionIndexes = await psTransactionRepo.GetTransactionIndexes(transQuery);

        if(transactionIndexes.Count == 0)
        {
            return false;
        }

        return await psTransactionRepo.UpdateTransactionProcessed(transactionIndexes);
    }

    public static ImportRetValue GetImportRetValue(ResponsePayload responsePayload, string entityName)
    {
        ImportRetValue _res = new ImportRetValue();

        var response = JsonConvert.SerializeObject(responsePayload);
        return new ImportRetValue()
        {
            EntityName = entityName,
            Pkey1 = responsePayload.TransactionIndex,
            Pkey2 = "TRANSACTDB",
            Extra = new Dictionary<string, string>()
            {
                { "ResponsePayload", response }
            },
            status = responsePayload.Status == "ACCEPTED" ? ImportIntegrationMessageStatus.StagedAwaitingProcessing : ImportIntegrationMessageStatus.PermanentlyFailed
        };

    }

    public static ResponsePayload GetGenericResponsePayload(string errorMessage, string? path = null)
    {
        return new ResponsePayload()
        {
            Status = "REJECTED",
            error = new List<ErrorModal>()
            {
                new ErrorModal()
                {
                    field = "genericerror",
                    errormessage = errorMessage,
                    path = path ?? string.Empty
                }
            }
        };
    }

    public static T? DeserializeObject<T>(string payload, string rootToken, ref ImportRetValue importRetValue, ILogger? logger = null) where T : class
    {
        ResponsePayload responsePayload = new ResponsePayload();

        if (string.IsNullOrWhiteSpace(payload))
        {
            var errorMessage = "Payload cannot be null or empty";
            logger?.LogError(errorMessage);
            importRetValue = GetImportRetValue(GetGenericResponsePayload(errorMessage, rootToken), rootToken);
            return null;
        }

        try
        {
            JObject json = JObject.Parse(payload);
            JToken? token = json.SelectToken(rootToken);

            if (token == null)
            {
                var errorMessage = $"Root '{rootToken}' token is missing in the provided JSON.";
                logger?.LogError(errorMessage);
                importRetValue = GetImportRetValue(GetGenericResponsePayload(errorMessage, rootToken), rootToken);
                return null;
            }

            string jsonString = token.ToString();
            logger?.LogInformation($"Deserializing JSON '{rootToken}' into {typeof(T).Name}");
            T? result = JsonConvert.DeserializeObject<T>(jsonString);
            logger?.LogInformation($"Successfully deserialized JSON '{rootToken}' into {typeof(T).Name}");

            if (result == null)
            {
                var errorMessage = $"Failed to deserialize '{rootToken}' into {typeof(T).Name}.";
                logger?.LogError(errorMessage);
                importRetValue = GetImportRetValue(GetGenericResponsePayload(errorMessage, rootToken), rootToken);
                return null;
            }

            return result;
        }
        catch (JsonReaderException e)
        {
            var errorMessage = "Invalid JSON format. [ " + e.Message + " ]";
            logger?.LogError(errorMessage);
            importRetValue = GetImportRetValue(GetGenericResponsePayload(errorMessage, rootToken), rootToken);
            return null;
        }
        catch (Exception e)
        {
            var errorMessage = "An error occurred while deserializing the payload. [ " + e.Message + " ]";
            logger?.LogError(errorMessage);
            importRetValue = GetImportRetValue(GetGenericResponsePayload(errorMessage, rootToken), rootToken);
            return null;
        }
    }
}