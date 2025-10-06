using corr.integration.common.model;
using corr.integration.domain;
using eps.radius.common.Interface;

namespace corr.integration.core.repo
{ 
    public interface IInkColorDefRepo : IScopedService
    {
        public Task<ResponsePayload> SaveInkColorDefImport(List<InkColorDefTranDto> orderImportDto);
    }
}