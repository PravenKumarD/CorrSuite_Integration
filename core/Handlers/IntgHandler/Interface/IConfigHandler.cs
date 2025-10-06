using corr.integration.common;
using corr.integration.intg.entity;
using domain.DomainObjects.IntgEntity;
using eps.radius.common.Interface;

namespace corr.integration.intg.handler;

public interface IConfigHandler : IScopedService
{
    Task<ApiResponse<List<AppConfigDto>>> GetConfigItems();
    public Task<ApiResponse<List<AppConfigDto>>> SaveConfigurations(List<AppConfigDto> configItems);
    ApiResponse<List<AppVersionDto>> GetAppVersions();
    Task<ApiResponse<bool>> TestConnection(DbConnectionConfigDto connStrDto);
    ApiResponse<bool> TestEFlowConnection(DbConnectionConfigDto connStrDto);
}