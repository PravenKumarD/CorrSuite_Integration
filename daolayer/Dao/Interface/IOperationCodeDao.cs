using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IOperationCodeDao : IScopedService
{
    Task<List<ExportData<OpCodeDto>>> GetAllOperationCodes(string query);
}