using corr.integration.common;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.daolayer;

public interface IItemDao : IScopedService
{
    Task<List<ExportData<ItemDto>>> GetAllItems(string query);
}