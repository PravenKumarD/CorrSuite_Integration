using corr.integration.intg.entity;
using eps.radius.common.Interface;

namespace corr.integration.core.intgrepo;

public interface IAppVersionRepo: IScopedService {
    List<AppVersionDto> GetAllVersions();
}