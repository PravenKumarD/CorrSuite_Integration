using corr.integration.domain;

public class MachineMessageHelper {
    public static string GetCostCenterMessage(BodMessage<MachineDto> message) {
        return BodMessageHelper.GetCostCenterMessage(message);
    }
}