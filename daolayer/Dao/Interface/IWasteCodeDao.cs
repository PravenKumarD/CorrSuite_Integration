using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IWasteCodeDao : IScopedService
{
    Task<List<ExportData<WastReasDto>>> GetAllWasteCodes(string query);
}