using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using static core.Extensions.BODExtension;
using EFI.COM.OAGIS.V4;
using corr.integration.common.exception;
using corr.integration.infrastructure.ctidbrepo;
using Microsoft.Extensions.Configuration;

namespace corr.integration.core.handler;
public interface IReceiveItemDataHandler: IImportDataHandler<LoadTagDto>
{
}

public class ReceiveItemDataHandler : IReceiveItemDataHandler
{
    private readonly HttpClient _httpClient;
    private IConfiguration _configuration;
    private readonly ILoadTagRepo _LoadTagRepo;
    private readonly ILogger<ReceiveItemDataHandler> _logger;
    public ReceiveItemDataHandler(ILogger<ReceiveItemDataHandler> logger, ILoadTagRepo LoadTagRepo, HttpClient httpClient, IConfiguration configuration)
    {
        _logger = logger;
        _LoadTagRepo = LoadTagRepo;
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation($"Received ProcessReceiveItem message with BODID: {message.BODID}");

        var receiveItemType = Deserialize<ProcessReceiveItemTypeEFI>(message.Payload);

        _logger.LogInformation($"Deserialized ProcessReceiveItem message with BODID: {message.BODID} without any errors.");

        var rItem = receiveItemType.DataArea.ReceiveItem.Any() ?
                    (from receiveItem in receiveItemType.DataArea.ReceiveItem
                     from receiveLine in receiveItem.ReceiveItemLine
                     from itemInstance in receiveLine.ItemInstance
                     from itemInstancePackaging in itemInstance.Packaging
                     let quantity = itemInstancePackaging.Quantity.Any() ? itemInstancePackaging.Quantity.FirstOrDefault()?.Value ?? 0 : 0
                     let startTime = itemInstancePackaging.DMIData != null ? itemInstancePackaging.DMIData.StartDateTime : string.Empty
                     let endTime = itemInstancePackaging.DMIData != null ? itemInstancePackaging.DMIData.EndDateTime : string.Empty
                     from itemInstancePackagingExtension in itemInstancePackaging.Extension
                     let autoCountId = itemInstancePackagingExtension.IDSet.Any() ? itemInstancePackagingExtension
                                                                                     .IDSet
                                                                                     .FirstOrDefault(id => id.idSetType == IDSetEnumerationTypeEFI.CostCenter)?
                                                                                     .ID.FirstOrDefault()?.Value ?? string.Empty
                                                                                 : string.Empty
                     let trackingID = itemInstancePackagingExtension.IDSet.Any() ? itemInstancePackagingExtension.IDSet
                                                                                 .FirstOrDefault(id => id.idSetType == IDSetEnumerationTypeEFI.Tracking)?
                                                                                 .ID.FirstOrDefault()?.Value ?? string.Empty
                                                                                 : string.Empty
                     from extension in receiveLine.Extension
                     let taskId = extension.IDSet.Any() ? extension.IDSet.FirstOrDefault(id => id.idSetType == IDSetEnumerationTypeEFI.Operation)?
                                                         .ID.FirstOrDefault(id => id.schemeAgencyID == SchemeAgencyEnumerationTypeEFI.PLM)?
                                                         .Value ?? string.Empty
                                                         : string.Empty
                     let item = extension.IDSet.Any() ? extension.IDSet.FirstOrDefault(id => id.idSetType == IDSetEnumerationTypeEFI.Item)?
                                                         .ID.FirstOrDefault(id => id.schemeAgencyID == SchemeAgencyEnumerationTypeEFI.PLM)?
                                                         .Value ?? string.Empty
                                                         : string.Empty
                     let job = extension.IDSet.Any() ? extension.IDSet.FirstOrDefault(id => id.idSetType == IDSetEnumerationTypeEFI.Job)?
                                                         .ID.FirstOrDefault(id => id.schemeAgencyID == SchemeAgencyEnumerationTypeEFI.PLM)?
                                                         .Value ?? string.Empty
                                                         : string.Empty
                     let form = extension.IDSet.Any() ? extension.IDSet.FirstOrDefault(id => id.idSetType == IDSetEnumerationTypeEFI.Form)?
                                                         .ID.FirstOrDefault(id => id.schemeAgencyID == SchemeAgencyEnumerationTypeEFI.PLM)?
                                                         .Value ?? string.Empty
                                                         : string.Empty
                     select new LoadTagDto
                     {
                         TaskId = taskId,
                         AutoCountMachineId = autoCountId,
                         SheetsPerload = (int)quantity,
                         LoadCreationTime = !string.IsNullOrEmpty(endTime) ? DateTimeOffset.Parse(endTime).DateTime : DateTime.MinValue,
                         TagNumber = GetTrackingNumber(trackingID),
                         Item = item,
                         Job = job,
                         Operation = taskId,
                         Form = form,
                         VendorTicketNumber = trackingID
                     }).FirstOrDefault()
                    : null;

        if (rItem == null)
        {
            throw new CorrIntgBizException("Either no data found OR required fields like Operation, CostCenter, TrackingID not found in the ProcessReceiveItem message payload.");
        }

        // Decode the task ID and assign it to recpective values.
        string[] parts = rItem.TaskId.Split(new[] { '-', '_' });
        if (parts.Length != 5)
        {
            throw new CorrIntgBizException("Operation under ReceiveItem->ReceiveItemLine->Extension->IDSet in the ProcessReceiveItem is in invalid format. Expected format is 'OrderID-PartID_OrderSplitNumber-OperationNo_OPerationSplitNumber'.");
        }

        rItem.OrderID = parts[0];
        rItem.PartID = parts[1];
        rItem.SplitNumber = int.Parse(parts[2]);
        rItem.OperationNo = int.Parse(parts[3]);
        rItem.OPSplitNumber = int.Parse(parts[4]);
        List<LoadTagDto> _loadTagsDto = new List<LoadTagDto>() { rItem };
        _logger.LogInformation($"LoadTagDto object created successfully for task ID : {rItem.TaskId}");
        List<LoadTagDto> _loadTagsDtoUpdated = await _LoadTagRepo.CreateOrUpdateLoadTag(_loadTagsDto);

        string printqueueApiBaseURL = _configuration.GetValue<string>("PrintQueueAPIURL");
        if (!string.IsNullOrEmpty(printqueueApiBaseURL))
        {
            await SubmitPrintLoadTag(rItem.TagNumber); // Async call to print the load tag
        }
        
        _logger.LogInformation($"Processed ProcessReceiveItem message successfully with BODID: {message.BODID}");

        return new ImportRetValue()
        {
            EntityName = "ItemReceipts",
            Pkey1 = rItem.TagNumber.ToString() ?? string.Empty,
            Pkey2 = rItem.TagNumber.ToString() ?? string.Empty,
            Extra = new Dictionary<string, string>() {
                { "status", "Accepted" }
            }
        };

    }

    internal int GetTrackingNumber(string input)
    {
        _logger.LogInformation($"Processing AC4D TrackingNumber : {input}");
        var digits = new string(input.Where(char.IsDigit).ToArray());
        string lastEightDigits = digits.Length > 8 ? '9' + digits.Substring(digits.Length - 8) : '9' + digits;
        _logger.LogInformation($"AC4D Unit ID is : {lastEightDigits}");
        return int.TryParse(lastEightDigits, out int result) ? result : 0;
    }
    
    internal async Task SubmitPrintLoadTag(int tagNumber)
    {
        try
        {
            if (tagNumber == 0)
            {
                throw new CorrIntgBizException("Error: in SubmitPrintLoadTag() - unable to print load tag because tag number is 0");
            }

            string printQueueApiUrl = $"{_configuration.GetValue<string>("PrintQueueAPIURL")}/CTIPrintQueueApi/api/units/unit?id=";
            var url = $"{printQueueApiUrl}{tagNumber}";

            var responseFromPrintQueue = await _httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Post, url));
            var responseContent = await responseFromPrintQueue.Content.ReadAsStringAsync();
             _logger.LogInformation($"Submit tagNumber: {tagNumber} for print load tag - url print queue api: {url} - response: {responseContent}");

        }
        catch (Exception e)
        {
            throw new CorrIntgBizException($"Error: SubmitPrintLoadTag() - error message: {e.Message}");
        }
    }
}