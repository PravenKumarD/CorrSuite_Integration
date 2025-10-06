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
public interface IMachineProgressDataHandler: IImportDataHandler<ConvertingMachinePerformanceDto>
{
}

public class MachineProgressDataHandler: IMachineProgressDataHandler
{
    private readonly IConvertingMachinePerformanceRepo _ConvertingMachinePerformanceRepo;
    private readonly ILogger<MachineProgressDataHandler> _logger;
    public MachineProgressDataHandler(ILogger<MachineProgressDataHandler> logger, IConvertingMachinePerformanceRepo ConvertingMachinePerformanceRepo)
    {
        _logger = logger;
        _ConvertingMachinePerformanceRepo = ConvertingMachinePerformanceRepo;
    }

    public async Task<ImportRetValue> ImportData(ImportEventListenerDto eventListener, ImportEventHandlerDto handlerDto, eFlowMessage message)
    {
        _logger.LogInformation($"Received ProcessMachineProgress message with BODID: {message.BODID}");

        var MachineProgressType = Deserialize<ProcessMachineProgressCommandTypeEFI>(message.Payload);

        _logger.LogInformation($"Deserialized ProcessMachineProgress message with BODID: {message.BODID} without any errors.");

        var query = (from mpc in MachineProgressType.DataArea.MachineProgressCommand
                        from mp in mpc.MachineProgress 
                        let machineId = mp.autoCountId
                        let totalCount = mp.grossCounter
                        let plantId = mp.plantId
                        let runStartDate = mp.runStartDateTime 
                        let progressDateTime = mp.progressDateTime != null ? mp.progressDateTime : mp.runStartDateTime 
                        let eventCodes = mp.Event != null ? mp.Event.ToList() : new List<MachineProgressEventTypeEFI>()
                        let products = mp.Product != null ? mp.Product.ToList() : new List<MachineProgressProductTypeEFI>()
                        from p in products
                        select new
                        {
                            JobID = p.jobId,
                            TaskID = p.taskId,
                            MachineID = machineId,
                            GoodCount = p.netCounter,
                            TotalCount = totalCount,
                            PlantID = plantId,
                            ControllerOrderID = p.jobId,
                            RunStartDate = runStartDate,
                            EventCodes = eventCodes,
                            Products = products,
                            EventDateTime = progressDateTime

                        }).ToList();                                        



        if (query == null)
        {
            throw new CorrIntgBizException("No Valid payload received under Machine Progress. Cannot process the request.");
        }

        var firstQueryItem = query.FirstOrDefault();
        if (firstQueryItem == null)
        {
            throw new CorrIntgBizException("No valid data found in the query result.");
        }

        var rItem = new ConvertingMachinePerformanceDto{
                TaskID = firstQueryItem.TaskID,
                JobID = firstQueryItem.JobID,
                MachineID = firstQueryItem.MachineID,
                PlantId = firstQueryItem.PlantID,
                GoodCount = Convert.ToInt32(firstQueryItem.GoodCount),
                TotalCount = Convert.ToInt32(firstQueryItem.TotalCount),
                RunStartDate = DateTimeOffset.Parse(firstQueryItem.RunStartDate).DateTime,                
                EventDateTime = DateTimeOffset.Parse(firstQueryItem.EventDateTime).DateTime.ToString("yyyy-MM-dd HH:mm:ss")};
                

        if (rItem == null)
        {
            throw new CorrIntgBizException("No data found valid in the ProcessMaterialTransactionCommand message payload.");
        }

        // Decode the task ID and assign it to recpective values.
        string[] parts = rItem.TaskID.Split(new[] { '-', '_' });
        if (parts.Length != 5)
        {
            throw new CorrIntgBizException("TaskId under MachineProgressCommand->MachineProgress->Product->taskId in the ProcessMachineProgressCommand is in invalid format. Expected format is 'OrderID-PartID_OrderSplitNumber-OperationNo_OPerationSplitNumber'.");
        }

        rItem.OrderID = parts[0];
        rItem.PartID = parts[1];
        rItem.SplitNumber = int.Parse(parts[2]);
        rItem.OperationNo = int.Parse(parts[3]);
        rItem.OPSplitNumber = int.Parse(parts[4]);
        _logger.LogInformation($"ConvertingMachinePerformanceDto object created successfully for task ID : {rItem.TaskID}"); 
        List<ConvertingMachinePerformanceDto> _ConvertingMachinePerformanceDto = new List<ConvertingMachinePerformanceDto>() { rItem };
        List<ConvertingMachinePerformanceDto> _ConvertingMachinePerformanceDtoUpdated = await _ConvertingMachinePerformanceRepo.CreateOrUpdateMachineProgressTxn(_ConvertingMachinePerformanceDto);
        _logger.LogInformation($"Processed ProcessMachineProgress message successfully with BODID: {message.BODID}");
        return new ImportRetValue()
        {
            EntityName = "MachineProgress",
            Pkey1 = rItem.TaskID.ToString() ?? string.Empty,
            Pkey2 = rItem.TaskID.ToString() ?? string.Empty,
            Extra = new Dictionary<string, string>() {
                { "status", "Accepted" }
            }
        };

    }
}