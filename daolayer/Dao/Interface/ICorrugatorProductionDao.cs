using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface ICorrugatorProductionDao : IScopedService 
{
    Task<List<ExportData<CorrugatorProductionsDto>>> GetAllCorrugatorProductions(string transQuery, Dictionary<string, string> corrProdQueries);
}