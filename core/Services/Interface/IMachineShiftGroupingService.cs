using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.core.handler;

public interface IMachineShiftGroupingService : IScopedService {
    List<ExportData<MachineShiftDto>>GroupAndMap(List<AreaShiftDto> rawData);
}