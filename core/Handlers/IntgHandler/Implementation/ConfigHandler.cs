using com.efi.eflow.netclient.api;
using com.efi.eflow.netclient.data;
using corr.integration.common;
using corr.integration.core.intgrepo;
using corr.integration.intg.entity;
using domain.DomainObjects.IntgEntity;

namespace corr.integration.intg.handler;

public class ConfigHandler : IConfigHandler
{
    private readonly IAppConfigRepo _configRepo;
    private readonly IAppVersionRepo _appVersionRepo;
    public ConfigHandler(IAppConfigRepo configRepo, IAppVersionRepo appVersionRepo)
    {
        _configRepo = configRepo;
        _appVersionRepo = appVersionRepo;
    }
    public async Task<ApiResponse<List<AppConfigDto>>> GetConfigItems()
    {
        var resp = new ApiResponse<List<AppConfigDto>>();
        resp.Data = await _configRepo.GetAppConfig();
        // Merge the configurations with master list
        for (int i = 0; i < SetupConstants.AllConfigs.Length; i++)
        {
            if (resp.Data.Exists(x => x.Key == SetupConstants.AllConfigs[i]))
            {
                continue;
            }
            else
            {
                resp.Data.Add(new AppConfigDto { Key = SetupConstants.AllConfigs[i], Value = "" });
            }
        }
        return resp;
    }

    public async Task<ApiResponse<List<AppConfigDto>>> SaveConfigurations(List<AppConfigDto> configItems)
    {
        var resp = new ApiResponse<List<AppConfigDto>>();
        resp.Data = await _configRepo.SaveAppConfig(configItems);
        return resp;
    }

    public ApiResponse<List<AppVersionDto>> GetAppVersions()
    {
        List<AppVersionDto> versions = _appVersionRepo.GetAllVersions();
        return new ApiResponse<List<AppVersionDto>>
        {
            Data = versions
        };
    }

    public async Task<ApiResponse<bool>> TestConnection(DbConnectionConfigDto connStrDto)
    {
        var connStatus = await _configRepo.TestConnection(connStrDto);
        var resp = new ApiResponse<bool>
        {
            Data = connStatus,
            Message = connStatus ? "Connection successful" : "Connection failed",
        };
        return resp;
    }

    public ApiResponse<bool> TestEFlowConnection(DbConnectionConfigDto connStrDto)
    {
        try
        {
            if (string.IsNullOrEmpty(connStrDto.eFlowUrl))
            {
                return new ApiResponse<bool> { Data = false, Message = "eFlow URL is not configured." };
            }
            Uri uri = new Uri(connStrDto.eFlowUrl);
            eFlowClient eflClient = new eFlowClient();
            eFlowAddress eflAddress = eflClient.FindEFlowByIp(uri.Scheme, uri.Host, uri.Port);
            if (eflAddress == null)
            {
                return new ApiResponse<bool>{ Data = false };
            }
            return new ApiResponse<bool>{ Data = true };
        }
        catch
        {
            return new ApiResponse<bool> { Data = false };
        }
    }
}