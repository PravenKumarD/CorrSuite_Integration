using corr.integration.intg.entity;
using domain.DomainObjects.IntgEntity;
using eps.radius.common.Interface;

namespace corr.integration.core.intgrepo;

public interface IAppConfigRepo : IScopedService
{
    public Task<List<AppConfigDto>> GetAppConfig();
    public Task<List<AppConfigDto>> SaveAppConfig(List<AppConfigDto> appConfig);
    Task<bool> TestConnection(DbConnectionConfigDto connStrDto);
}