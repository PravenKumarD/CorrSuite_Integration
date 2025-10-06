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
public interface IMachineTransactionDataHandler: IImportDataHandler<MachineTransactionDto>
{
}

public class MachineTransactionDataHandler: IMachineTransactionDataHandler
{
    private readonly IMachineTransactionRepo _MachineTransactionRepo;
    private readonly ILogger<MachineTransactionDataHandler> _logger;
    public MachineTransactionDataHandler(ILogger<MachineTransactionDataHandler> logger, IMachineTransactionRepo MachineTransactionRepo)
    {
        _logger = logger;
        _MachineTransactionRepo = MachineTransactionRepo;
    }

    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation($"Received ProcessMachineTransaction message with BODID: {message.BODID}");

        var MachineTransactionType = Deserialize<ProcessMachineTransactionCommandTypeEFI>(message.Payload);

        _logger.LogInformation($"Deserialized ProcessMachineTransaction message with BODID: {message.BODID} without any errors.");

        var machineTransactionCommand = new MachineTransactionDto(MachineTransactionType);       
        if (machineTransactionCommand == null)
        {
            throw new CorrIntgBizException("No Valid payload received under Machine Transaction. Cannot process the request.");
        }

        // Decode the task ID and assign it to recpective values.
        if ((machineTransactionCommand.TaskId == null || machineTransactionCommand.TaskId == "") && (machineTransactionCommand.DmiCategory != Constant.MachineIdleCommand))
        {
            throw new CorrIntgBizException("TaskId under MachineSummary in the ProcessMachineTransactionCommand is null or empty. Cannot process the request.");
        }
        if ((machineTransactionCommand.TaskId != "") && (machineTransactionCommand.TaskId != null))
        {
            string[] parts = machineTransactionCommand.TaskId.Split(new[] { '-', '_' });
            if (parts.Length != 5)
            {
                throw new CorrIntgBizException("TaskId under MachineProgressCommand->MachineProgress->Product->taskId in the ProcessMachineProgressCommand is in invalid format. Expected format is 'OrderID-PartID_OrderSplitNumber-OperationNo_OPerationSplitNumber'.");
            }

            machineTransactionCommand.OrderID = parts[0];
            machineTransactionCommand.PartID = parts[1];
            machineTransactionCommand.SplitNumber = int.Parse(parts[2]);
            machineTransactionCommand.OperationNo = int.Parse(parts[3]);
            machineTransactionCommand.OPSplitNumber = int.Parse(parts[4]);
            _logger.LogInformation($"MachineTransactionDto object created successfully for task ID : {machineTransactionCommand.TaskId}");
        }
 
        List<MachineTransactionDto> _MachineTransactionDto = new List<MachineTransactionDto>() { machineTransactionCommand };

        List<MachineTransactionDto> _MachineTransactionDtoUpdated = await _MachineTransactionRepo.CreateOrUpdateMachineTransaction(_MachineTransactionDto);
        _logger.LogInformation($"Processed ProcessMachineTransaction message successfully with BODID: {message.BODID}");

        return new ImportRetValue()
        {
            EntityName = "MachineTransaction",
            Extra = new Dictionary<string, string>() {
                { "status", "Accepted" }
            }
        };

    }
}