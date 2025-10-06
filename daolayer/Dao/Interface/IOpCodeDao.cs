using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IOpCodeDao : IScopedService
{
    Task<List<ExportData<StopReasDto>>> GetAllOpCodes(string query);
}