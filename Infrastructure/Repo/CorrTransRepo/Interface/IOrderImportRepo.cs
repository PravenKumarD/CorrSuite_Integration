using corr.integration.common.model;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.core.repo
{ 
    public interface IOrderImportRepo : IScopedService
    {
        public Task<ResponsePayload> SaveOrderImport(OrderImportDto orderImportDto);
    }
}
