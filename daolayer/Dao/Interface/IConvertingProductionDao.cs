using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IConvertingProductionDao : IScopedService 
{
    Task<List<ExportData<ConvertingProductionsDto>>> GetAllConvertingProductions(string transQuery, Dictionary<string, string> convProdQueries);
}