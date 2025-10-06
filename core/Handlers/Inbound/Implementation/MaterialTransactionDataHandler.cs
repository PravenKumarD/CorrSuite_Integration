using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.domain;
using corr.integration.intg.entity;
using Microsoft.Extensions.Logging;
using static core.Extensions.BODExtension;
using EFI.COM.OAGIS.V4;
using corr.integration.common.exception;
using corr.integration.infrastructure.ctidbrepo;

namespace corr.integration.core.handler;
public interface IMaterialTransactionDataHandler: IImportDataHandler<LoadTagDto>
{
}

public class MaterialTransactionDataHandler: IMaterialTransactionDataHandler
{
    private readonly ILoadTagRepo _LoadTagRepo;
    private readonly ILogger<MaterialTransactionDataHandler> _logger;
    public MaterialTransactionDataHandler(ILogger<MaterialTransactionDataHandler> logger, ILoadTagRepo LoadTagRepo)
    {
        _logger = logger;
        _LoadTagRepo = LoadTagRepo;
    }

    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {        
        _logger.LogInformation($"Received ProcessMaterialTransaction message with BODID: {message.BODID}");

        var MaterialTransactionType = Deserialize<ProcessMaterialTransactionCommandTypeEFI>(message.Payload);

        _logger.LogInformation($"Deserialized ProcessMaterialTransaction message with BODID: {message.BODID} without any errors.");

        var _materialTransactionTypeEFI = (from mtc in MaterialTransactionType.DataArea.MaterialTransactionCommand
                                        from mt in mtc.MaterialTransaction
                                        select mt).FirstOrDefault();


        if (_materialTransactionTypeEFI == null)
        {
            throw new CorrIntgBizException("No Valid payload received under MaterialTransaction. Cannot process the request.");
        }

        if (!System.Text.RegularExpressions.Regex.IsMatch(_materialTransactionTypeEFI.rollId, @"^\d+$"))
        {
            throw new CorrIntgBizException("Invalid Roll ID format, expecting a numeric value. Cannot process the request.");
        }

        var rItem = new LoadTagDto{MaterialTransactionId = _materialTransactionTypeEFI.materialTransactionId,
                        PresetupWaste = _materialTransactionTypeEFI.whiteWaste,
                        DamageCodeId = _materialTransactionTypeEFI.damageCodeId,
                        PlantID = _materialTransactionTypeEFI.plantId,
                        AutoCountMachineId = _materialTransactionTypeEFI.autoCountId,
                        StartDateTime = DateTimeOffset.Parse(_materialTransactionTypeEFI.startDateTime).DateTime,
                        EndDateTime = DateTimeOffset.Parse(_materialTransactionTypeEFI.endDateTime).DateTime,                        
                        EmployeeId = _materialTransactionTypeEFI.employeeId,
                        Job = _materialTransactionTypeEFI.jobId,
                        TaskId = _materialTransactionTypeEFI.taskId,
                        GrossQuantity = _materialTransactionTypeEFI.grossQuantity,
                        RemainingQuantity = _materialTransactionTypeEFI.remainingQuantity,
                        TagNumber = int.Parse(_materialTransactionTypeEFI.rollId),
                        MaterialId = _materialTransactionTypeEFI.materialId};

        if (rItem == null)
        {
            throw new CorrIntgBizException("No data found valid in the ProcessMaterialTransactionCommand message payload.");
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
        List<LoadTagDto> _loadTagsDtoUpdated = await _LoadTagRepo.CreateOrUpdateMaterialTxn(_loadTagsDto);
        _logger.LogInformation($"Processed ProcessMaterialTransaction message successfully with BODID: {message.BODID}");
        return new ImportRetValue()
        {
            EntityName = "MaterialTransaction",
            Pkey1 = rItem.TaskId.ToString() ?? string.Empty,
            Pkey2 = rItem.TaskId.ToString() ?? string.Empty,
            Extra = new Dictionary<string, string>() {
                { "status", "Accepted" }
            }
        };

    }
}