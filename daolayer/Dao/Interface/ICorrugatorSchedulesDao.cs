using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface ICorrugatorSchedulesDao : IScopedService 
{
    Task<List<ExportData<CorrugatorSchedulesDto>>> GetAllCorrugatorSchedules(string transQuery, string corrSchedulesQueries);
}