using corr.integration.common;
using corr.integration.domain;
using corr.integration.intg.entity;
using EFI.COM.OAGIS.V4;
using Microsoft.Extensions.Logging;
using System.Xml.Linq;
using static core.Extensions.BODExtension;

namespace corr.integration.core.handler;

public interface IMaterialTransactionAcknowledgeExportDataHandler : IExportDataHandler<ImportAcknowledgeDto> { }

public class MaterialTransactionAcknowledgeExportDataHandler : IMaterialTransactionAcknowledgeExportDataHandler
{
    private readonly ILogger<MaterialTransactionAcknowledgeExportDataHandler> _logger;
    private readonly IImportAcknowledgeHandlerContextAccessor _contextAccessor;
    private const string TOPIC_NAME = "ProcessMaterialTransactionCommand";

    public MaterialTransactionAcknowledgeExportDataHandler(ILogger<MaterialTransactionAcknowledgeExportDataHandler> logger, IImportAcknowledgeHandlerContextAccessor contextAccessor)
    {
        _logger = logger;
        _contextAccessor = contextAccessor;
    }

    public async Task<List<ExportData<ImportAcknowledgeDto>>> GetBulkDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
        return new List<ExportData<ImportAcknowledgeDto>>(); // Return empty list if no data found
    }

    public async Task<List<ExportData<ImportAcknowledgeDto>>> GetDataForExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, ExportTransactionDto exportTransaction)
    {
       if (_contextAccessor.Current == null)
        {
            return new List<ExportData<ImportAcknowledgeDto>>();
        }

        var data = _contextAccessor?.Current?.ImportMessageRepo.GetLastProcessedItem(TOPIC_NAME, eventListenerStatus.lastreadindex).GetAwaiter().GetResult();
        if (data == null)
            {
                _logger.LogInformation("No data found for processing.");
                return new List<ExportData<ImportAcknowledgeDto>>(); // Return empty list if no data found
            }

        eventListenerStatus.lastreadindex = data?.Id ?? eventListenerStatus.lastreadindex; 

        return new
            List<ExportData<ImportAcknowledgeDto>>
            {
                new ExportData<ImportAcknowledgeDto>
                {
                    Data = new ImportAcknowledgeDto
                    {
                        CorrelationId = data?.BodId,
                        DataArea = GetUpdatedXML(data)
                    },
                    Extra = new Dictionary<string, string>()
                    {
                        { "Key", "Value" }
                    }
                }
            };
        
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<AreaShiftDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessBulkPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ImportAcknowledgeDto>> data)
    {
        return true;
    }

    public async Task<bool> ProcessPostExport(EventListenerDto eventListener, EventListenerStatusDto eventListenerStatus, List<ExportData<ImportAcknowledgeDto>> data)
    {
        return true;
    }

    private string GetUpdatedXML(ImportIntegrationMessageDto data)
    {
        if (data == null || string.IsNullOrEmpty(data.Payload))
            return string.Empty;

        var processMaterialTransactionCommand = Deserialize<ProcessMaterialTransactionCommandTypeEFI>(data.Payload);

        var dataArea = processMaterialTransactionCommand?.DataArea;

        if (dataArea == null)
            throw new InvalidOperationException("Missing <DataArea> node.");

        var commandNode = dataArea.MaterialTransactionCommand.Where(cmd => cmd.MaterialTransaction != null).FirstOrDefault();
        if (commandNode == null)
            throw new InvalidOperationException("Missing <MaterialTransactionCommand> node.");

        var materialTransactionNodes = commandNode.MaterialTransaction;

        var materialTransactionNode = materialTransactionNodes?.Where(ms => ms != null).FirstOrDefault();

        if (materialTransactionNode != null)
        {
            if (data.Error?.Length == 0 && data.Status == ImportIntegrationMessageStatus.Processed)
            {
                materialTransactionNode.actionCode = ActionCodeEnumerationTypeEFI.Accepted;
            }
            else
            {
                materialTransactionNode.actionCode = ActionCodeEnumerationTypeEFI.Rejected;
                materialTransactionNode.Extension =
                [   new AllExtensionTypeEFI
                    {
                        ErrorInformation = new ErrorInformationTypeEFI
                        {
                            userMessage = data.Error ?? string.Empty
                        }
                    }
                ];
            }
        }
        var commandNodeString = Serialize(commandNode);
        if (commandNodeString.StartsWith("<?xml"))
        {
            int index = commandNodeString.IndexOf("?>");
            if (index != -1)
                commandNodeString = commandNodeString.Substring(index + 2).TrimStart();
        }
        var base64String = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(commandNodeString));

        return base64String;
    }
}