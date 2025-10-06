
using corr.integration.ctidb.model;
using corr.integration.domain;

public static class CustomerMaterialDefaultsMapping
{
    public static CustomerMaterialDefaultsDto? ToDto(this CustomerMaterialDefaults? entity)
    {
        if (entity == null) return null;
        return new CustomerMaterialDefaultsDto
        {
            CustomerMaterialDefaultsLink = entity.CustomerMaterialDefaultsLink,
            CustomerLink = entity.CustomerLink,
            MaterialDefaultLink = entity.MaterialDefaultLink,
            MaterialQuantity = entity.MaterialQuantity,
            DataDT2301 = entity.DataDT2301,
            DataDT2302 = entity.DataDT2302,
            DataDT2303 = entity.DataDT2303,
            DataDT2304 = entity.DataDT2304,
            DataDT2305 = entity.DataDT2305,
            DataFloat2301 = entity.DataFloat2301,
            DataFloat2302 = entity.DataFloat2302,
            DataFloat2303 = entity.DataFloat2303,
            DataFloat2304 = entity.DataFloat2304,
            DataFloat2305 = entity.DataFloat2305,
            DataInt2301 = entity.DataInt2301,
            DataInt2302 = entity.DataInt2302,
            DataInt2303 = entity.DataInt2303,
            DataInt2304 = entity.DataInt2304,
            DataInt2305 = entity.DataInt2305,
            DataStr2301 = entity.DataStr2301,
            DataStr2302 = entity.DataStr2302,
            DataStr2303 = entity.DataStr2303,
            DataStr2304 = entity.DataStr2304,
            DataStr2305 = entity.DataStr2305,
            Material = entity.Material == null ? null : new MaterialDto
            {
                MaterialID = entity.Material.MaterialId,
            }
        };
    }
}
