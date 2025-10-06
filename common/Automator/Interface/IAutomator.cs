using eps.radius.common.Interface;

namespace corr.integration.common.interceptor;

public interface IAutomator<T> where T : IPlantEntity
{
    Task<AutomatorResponse<T>> AskAutomator(AutomatorRequest<T> request);
    Task<AutomatorResponse<T>> SendToAutomator(AutomatorRequest<T> request);
}