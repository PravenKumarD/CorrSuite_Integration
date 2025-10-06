using corr.integration.common;
using corr.integration.domain;
using corr.integration.infrastructure.ctidbrepo;
using Microsoft.Extensions.Logging;

namespace corr.integration.core.handler;

public class SupplierHandler : ISupplierHandler
{
    private readonly ISupplierRepo _supplierRepo;
    private readonly ILogger<SupplierHandler> _logger;

    public SupplierHandler(ISupplierRepo supplierRepo, ILogger<SupplierHandler> logger)
    {
        _supplierRepo = supplierRepo;
        _logger = logger;
    }

    // public async Task<ApiResponse<List<SupplierDto>>> CreateOrupdateSupplierAsync(SupplierDto[] supplierDto)
    // {
    //     // SupplierDto.ValidateEntityList(supplierDto);

    //     // List<SupplierDto> _supplierDto = await _supplierRepo.CreateOrUpdateSupplierAsync(supplierDto);
    //     // return new ApiResponse<List<SupplierDto>>(_supplierDto);
    // }
}