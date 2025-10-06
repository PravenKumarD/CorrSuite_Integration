using corr.ctidb.dbcontext;
using corr.integration.common;
using corr.integration.core.repo;
using corr.integration.ctidb.model;
using corr.integration.domain;
using corr.integration.infrastructure;
using CTI.RollStockManagementService.Utilities;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using Newtonsoft.Json;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq.Expressions;
using System.Text.Json.Nodes;
using static corr.integration.ctidb.model.Representative;
using static corr.integration.infrastructure.Units;

namespace corr.integration.daolayer;

public class ProductSpecDao : IProductSpecDao
{
    IDbConnection _connection;
    private readonly HttpClient _httpClient;
    private IConfiguration _configuration;
    private CorrDataDbContext dbContext;

    protected UnitSystems unitSystem
    {
        get
        {
            bool isImperial = dbContext.ConfigSettings.Any(p => p.Item == "Units of Measure" && p.Setting == "Imperial");
            if (isImperial)
            {
                Units.SetUnitSystem(UnitSystems.Imperial);
                return UnitSystems.Imperial;
            }
            else
                return UnitSystems.Metric;
        }
    }

    public ProductSpecDao(ICorrBizDBConnection connection, HttpClient httpClient, IConfiguration configuration, CorrDataDbContext ctiDbContext)
    {
        _connection = connection.GetSqlConnection();
        _httpClient = httpClient;
        _configuration = configuration;
        dbContext = ctiDbContext;
    }

    public async Task<List<ExportData<ProductSpecDto>>> GetAllProductSpecs(string query)
    {
        var result = await _connection.QueryAsync<ProductSpecQueryDto>(query);
        return result.Select(x =>
        {
            return new ExportData<ProductSpecDto>
            {
                Data = GetProductSpecSync(x)
            };
        }).ToList();
    }

    public async Task<List<ExportData<ProductSpecDto>>> GetAllProductSpecsData(string query)
    {
        var result = (await _connection.QueryAsync<ProductSpecQueryDto>(query)).ToList();

        return result.Select(x =>
        {
            return new ExportData<ProductSpecDto>
            {
                Data = GetProductSpecSync(x)
            };
        }).ToList();

    }

    private ProductSpecDto GetProductSpecSync(ProductSpecQueryDto x)
    {
        try
        {
            UnitConversion.setDefaultCurrency(dbContext, -1);
            return GetProductSpec(x.ProductLink);

        }
        catch (Exception ex)
        {
            throw new Exception($"Error fetching ProductSpec data: {ex.Message}", ex);
        }
    }

    public ProductSpecDto GetProductSpecAPI(int productLink)
    {
        try
        {
            UnitConversion.setDefaultCurrency(dbContext, -1);
            return GetProductSpec(productLink);

        }
        catch (Exception ex)
        {
            throw new Exception($"Error fetching ProductSpec data: {ex.Message}", ex);
        }
    }

    Product currentProduct = null;
    public ProductSpecDto GetProductSpec(int productLink, int productRevisionLink = 0, int? estimateLink = 0)
    {
        UnitConversion.setDefaultCurrency(dbContext, -1);
        var itemSpecRoot = new ProductSpecDto
        {
            ProductLink = productLink,
            ItemSpec = GetItemSpecDto(productLink, productRevisionLink, estimateLink),
            ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, productLink, ExternalCode.ExternalCodeTypes.PRODUCT)
        };
        MapOperationsToProductSpecDto(itemSpecRoot, productLink);
        return itemSpecRoot;
    }


    private ItemSpecDto GetItemSpecDto(int productLink, int productRevisionLink = 0, int? estimateLink = 0)
    {
        ItemSpecDto ItemSpecDto = new ItemSpecDto();

        var p1 = dbContext.Products
            .AsNoTracking()
            .Where(c => c.ProductLink == productLink)

            .Include(c => c.ProductStyle)
            .Include(c => c.Customer)
            .Include(c => c.ProductRevisions)
                 .ThenInclude(r => r.ProductDimensions)
                     .ThenInclude(pd => pd.Score)

            .Include(c => c.ProductRevisions)
                .ThenInclude(r => r.ProductOperations)
                    .ThenInclude(po => po.ProductMaterials)
                        .ThenInclude(pm => pm.Material)
                            .ThenInclude(m => m.MaterialType)

            .Include(c => c.ProductRevisions)
                .ThenInclude(r => r.ProductOperations)
                    .ThenInclude(po => po.Pbsoperation)

            .FirstOrDefault();

        if (p1 == null)
            throw new Exception($"Product with link {productLink} not found.");
        else currentProduct = p1;

        ItemSpecDto.ItemID = currentProduct.SpecId;
        ItemSpecDto.Specification = new List<SpecificationDto>();

        MapRevisionToItemSpecDto(ItemSpecDto, currentProduct, productRevisionLink, estimateLink);


        ProductRevision productRevision = currentProduct?.CurrentRevision;
        if (productRevisionLink > 0)
        {
            // If a specific revision is requested, filter the product's revisions
            productRevision = currentProduct.ProductRevisions.FirstOrDefault(r => r.ProductRevisionLink == productRevisionLink);
        }

        MapProductToItemSpecDto(ItemSpecDto, currentProduct, productRevision);
        MapBOMToItemSpecDto(ItemSpecDto, currentProduct, productRevision);
        MapToolsToItemSpecDto(ItemSpecDto, currentProduct, productRevision);



        return ItemSpecDto;
    }

    private Product GetProductByLink(int productLink) => currentProduct;

    private void MapOperationsToProductSpecDto(ProductSpecDto itemSpecRoot, int productLink)
    {
        itemSpecRoot.Operations = new List<SpecOperationDto>();
        var product = GetProductByLink(productLink);

        ProductRevision productRevision = product?.CurrentRevision;

        if (productRevision?.ProductOperations == null) return;
        foreach (var operation in productRevision.ProductOperations)
        {
            var operationDto = new SpecOperationDto
            {
                Name = operation.Pbsoperation.OperationName,
                Properties = MapOperationProperties(operation)
            };
            itemSpecRoot.Operations.Add(operationDto);
        }
    }

    private void MapOperationsToProductSpecDto(ProductSpecDto itemSpecRoot, int productLink, int productRevisionLink)
    {
        itemSpecRoot.Operations = new List<SpecOperationDto>();
        var product = GetProductByLink(productLink);

        // If a specific revision is requested, filter the product's revisions
        ProductRevision productRevision = product.ProductRevisions.FirstOrDefault(r => r.ProductRevisionLink == productRevisionLink);

        if (productRevision?.ProductOperations == null) return;
        foreach (var operation in productRevision.ProductOperations)
        {
            var operationDto = new SpecOperationDto
            {
                Name = operation.Pbsoperation.OperationName,
                Properties = MapOperationProperties(operation)
            };
            itemSpecRoot.Operations.Add(operationDto);
        }
    }

    // Refactor: Extracted mapping of operation properties
    private List<OperationPropertyDto> MapOperationProperties(ProductOperation operation)
    {
        if (string.IsNullOrEmpty(operation.OperationProperties))
            return new List<OperationPropertyDto>();

        var properties = JsonConvert.DeserializeObject<Dictionary<string, string>>(operation.OperationProperties);
        var result = new List<OperationPropertyDto>();
        if (properties == null) return result;
        foreach (var property in properties)
        {
            var propertyDto = new OperationPropertyDto { Name = property.Key };
            propertyDto.Value = GetOperationPropertyValue(operation.Pbsoperation.OperationType, property.Value);
            result.Add(propertyDto);
        }
        return result;
    }

    // Refactor: Switch logic for property value (fix type conversion)
    private string GetOperationPropertyValue(object operationTypeObj, string value)
    {
        if (operationTypeObj == null)
            return value;
        // StandardOperationTypes is a nested enum of PBSOperation, but may be defined as a class with int constants, not a C# enum
        int operationTypeInt = 0;
        if (operationTypeObj is int)
            operationTypeInt = (int)operationTypeObj;
        else if (operationTypeObj is short)
            operationTypeInt = (short)operationTypeObj;
        else if (operationTypeObj is long)
            operationTypeInt = (int)(long)operationTypeObj;
        else
            return value;

        // Use the int values for switch
        switch (operationTypeInt)
        {
            case 1: // PRINT
            case 2: // PRINT_DIGITAL
            case 3: // PRINT_VERSATILE
                return Enum.TryParse<Limit.TypeOfPrint>(value, out var printType) ? printType.ToString() : value;
            case 4: // APPLY_COATING
                return Enum.TryParse<Limit.TypeOfCoating>(value, out var coatingType) ? coatingType.ToString() : value;
            case 5: // JOINT
                return Enum.TryParse<Limit.JointType>(value, out var jointType) ? jointType.ToString() : value;
            case 6: // FOLD
                return Enum.TryParse<Limit.TypeOfFold>(value, out var foldType) ? foldType.ToString() : value;
            case 7: // SLOT
                return Enum.TryParse<Limit.Slot>(value, out var slotType) ? slotType.ToString() : value;
            case 8: // APPLY_LABEL
                return Enum.TryParse<Limit.LabelPlacement>(value, out var labelType) ? labelType.ToString() : value;
            default:
                return value;
        }
    }

    private AddressDto getAddress(Customer customer, int addressLink)
    {
        return customer.Addresses?.Where(ad => ad.AddressLink == addressLink).Select(a => new AddressDto
        {
            Name = a.Name ?? string.Empty,
            Country = ExternalCode.GetExternalISOCodeId(a.Country, ExternalCode.ExternalCodeDictionaryTypes.COUNTRY, dbContext),
            City = a.City ?? string.Empty,
            State = ExternalCode.GetExternalISOCodeId(a.State, ExternalCode.ExternalCodeDictionaryTypes.SUBDIVISION, dbContext),
            Address1 = a.Address1 ?? string.Empty,
            Address2 = a.Address2 ?? string.Empty,
            Zip = a.Zip ?? string.Empty,
            Phone = a.Phone ?? string.Empty,
            AddressLink = a.AddressLink,
            AddressID = a.AddressId,
            ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, a.AddressLink, ExternalCode.ExternalCodeTypes.ADDRESS)
        }).FirstOrDefault();

    }

    private void MapToolsToItemSpecDto(ItemSpecDto ItemSpecDto, Product p, ProductRevision productRevision)
    {
        ItemSpecDto.Tools = new List<ToolDto>();
        foreach (var productOp in productRevision.ProductOperations)
        {
            if (productOp.ProductToolings == null || !productOp.ProductToolings.Any())
            {

                productOp.ProductToolings = dbContext.ProductToolings
                    .Where(pt => pt.ProductOperationLink == productOp.ProductOperationLink).ToList();
            }

            if (productOp.ProductToolings != null && productOp.ProductToolings.Count > 0 && productOp.ToolLink.GetValueOrDefault() > 0)
            {
                var tool = dbContext.Tools.Where(t => t.ToolLink == productOp.ToolLink).Include(t => t.ToolType1)
                 .FirstOrDefault();
                if (tool != null)
                {
                    ToolDto toolDto = new ToolDto();
                    toolDto.ToolID = tool.ToolId.ToString();
                    toolDto.ToolType = tool.ToolType1.ToolTypeDescription;
                    toolDto.ToolStatus = new CodeDescriptionDto()
                    {
                        Code = tool.ToolStatus.ToString(),
                        Description = ((Tool.ToolStatuses)tool.ToolStatus).ToString()
                    };
                    ItemSpecDto.Tools.Add(toolDto);
                }
            }
        }
    }

    private void MapBOMToItemSpecDto(ItemSpecDto ItemSpecDto, Product p, ProductRevision productRevision)
    {
        ItemSpecDto.BOM = new List<BOMDto>();

        if (productRevision.ProductMaterials == null || !productRevision.ProductMaterials.Any())
        {
            // Load ProductMaterials if not already loaded
            productRevision.ProductMaterials = dbContext.ProductMaterials
                .Where(pm => pm.ProductRevisionLink == productRevision.ProductRevisionLink)
                .Include(pm => pm.Material)
                    .ThenInclude(m => m.MaterialType)
                .ToList();
        }

        foreach (var bom in productRevision.ProductMaterials)
        {
            BOMDto bomDto = new BOMDto();
            bomDto.BOMMaterialInstance = bom.ProductMaterialLink;
            bomDto.MaterialID = bom.Material.MaterialId.ToString();
            bomDto.MaterialName = bom.Material.MaterialDescription;
            bomDto.MaterialType = bom.Material.MaterialType.MaterialTypeName;
            ItemSpecDto.BOM.Add(bomDto);

        }

    }

    private void MapProductToItemSpecDto(ItemSpecDto ItemSpecDto, Product p, ProductRevision productRevision)
    {
        ItemSpecDto.Product = new ProductDto();
        ItemSpecDto.Product.ProductStyle = new CodeDescriptionDto()
        {
            Code = p.ProductStyle.ProductStyleId,
            Description = p.ProductStyle.ProductStyleDescription
        };

        ItemSpecDto.Product.MeasuringSystem = unitSystem.ToString();

        var Dims = productRevision.GetProductDimensions().Where(pd =>
                    pd.DimensionId == (int)ProductDimension.DimensionParameter.FD ||
                    pd.DimensionId == (int)ProductDimension.DimensionParameter.FL ||
                    pd.DimensionId == (int)ProductDimension.DimensionParameter.FW ||
                    pd.DimensionId == (int)ProductDimension.DimensionParameter.NO ||
                    pd.DimensionId == (int)ProductDimension.DimensionParameter.NU ||
                    pd.DimensionId == (int)ProductDimension.DimensionParameter.SW ||
                    pd.DimensionId == (int)ProductDimension.DimensionParameter.IB ||
                    pd.DimensionId == (int)ProductDimension.DimensionParameter.SL)
                    .ToDictionary(pd => pd.DimensionId, pd => pd.Value);

        ItemSpecDto.Product.Dimensions = new DimensionsDto();


        ItemSpecDto.Product.Dimensions.Length = getDimension(Dims, ProductDimension.DimensionParameter.FL);
        ItemSpecDto.Product.Dimensions.Width = getDimension(Dims, ProductDimension.DimensionParameter.FW);
        ItemSpecDto.Product.Dimensions.Height = getDimension(Dims, ProductDimension.DimensionParameter.FD);
        //ItemSpecDto.Product.Dimensions.NetArea = getDimension(Dims, ProductDimension.DimensionParameter.NO);

        MapMaterialToProduct(ItemSpecDto.Product, p, Dims, productRevision);
        MapPrintingToProduct(ItemSpecDto.Product, p, productRevision);
        MapCoatingToProduct(ItemSpecDto.Product, p, productRevision);
        MapManufacturingToProduct(ItemSpecDto.Product, p, productRevision);
        MapPackagingToProduct(ItemSpecDto.Product, p, Dims, productRevision);
    }

    private void MapPackagingToProduct(ProductDto product, Product p, Dictionary<int, double> dims, ProductRevision productRevision)
    {
        product.Packaging = new PackagingDto();
        product.Packaging.Bundling = new BundlingDto();
        product.Packaging.Bundling.ItemsPerBundle = getDimension(dims, ProductDimension.DimensionParameter.IB)?.Quantity;
        int? productMaterialLink = productRevision.ProductOperations.FirstOrDefault(po => po.Pbsoperation.OperationType == Pbsoperation.StandardOperationTypes.APPLY_BUNDLE_STRAPPING)?.ProductMaterials?.FirstOrDefault()?.ProductMaterialLink;
        int? materialLink = dbContext.ProductMaterials.Where(x => x.ProductMaterialLink == productMaterialLink).FirstOrDefault()?.MaterialLink;
        product.Packaging.Bundling.BundlingMaterial = dbContext.Materials.Where(x => x.MaterialLink == materialLink).FirstOrDefault()?.MaterialId;
    }

    private void MapManufacturingToProduct(ProductDto product, Product p, ProductRevision productRevision)
    {
        product.Manufacturing = new ManufacturingDto();
        product.Manufacturing.NumberOutPerSheet = productRevision.NumberOut;
        product.Manufacturing.PanelCount = productRevision.GetProductDimensions().Where(pd => pd.DimensionId == (int)ProductDimension.DimensionParameter.PA).Count();
        product.Manufacturing.SlotCount = productRevision.GetProductDimensions().Where(pd => pd.DimensionId == (int)ProductDimension.DimensionParameter.AA).Count();

    }

    private void MapCoatingToProduct(ProductDto product, Product p, ProductRevision productRevision)
    {
        product.Coatings = new List<CoatingDto>();
        foreach (var coating in productRevision.ProductOperations)
        {
            if (coating.Pbsoperation.OperationType == Pbsoperation.StandardOperationTypes.APPLY_COATING)
            {
                foreach (var coat in coating.ProductMaterials)
                {
                    CoatingDto coatingDto = new CoatingDto();
                    var materialProperty = JsonConvert.DeserializeObject<PropertyCoating>(coating.OperationProperties);
                    coatingDto.Type = ((Limit.TypeOfCoating)materialProperty?.TypeOfCoating).ToString();
                    coatingDto.Placement = materialProperty?.Placement;

                    product.Coatings.Add(coatingDto);
                }

            }
        }

    }

    private void MapPrintingToProduct(ProductDto product, Product p, ProductRevision productRevision)
    {
        product.Printing = new PrintingDto();


        product.Printing.Print = new List<PrintDto>();

        foreach (var print in productRevision.ProductOperations)
        {
            if (print.Pbsoperation.OperationType == Pbsoperation.StandardOperationTypes.PRINT || print.Pbsoperation.OperationType == Pbsoperation.StandardOperationTypes.PRINT_DIGITAL || print.Pbsoperation.OperationType == Pbsoperation.StandardOperationTypes.PRINT_VERSATILE)
            {
                PrintDto printDto = new PrintDto();
                printDto.ArtworkID = print.Pbsoperation.OperationName;
                var result = JsonConvert.DeserializeObject<PropertyPrinting>(print.OperationProperties);
                printDto.Placement = ((Limit.TypeOfPrint)result?.TypeOfPrint).ToString();
                printDto.NumberOfColors = result?.NumberOfColors ?? 0;
                printDto.PrintTypeRequired = result?.IsCorrugatorPrinting == true ? "Corrugator" : "Flexo";
                printDto.Colors = new List<ColorDto>();


                foreach (var color in print.ProductMaterials)
                {
                    ColorDto colorDto = new ColorDto();
                    colorDto.Color = color.Material.MaterialId.ToString();
                    var materialProperty = JsonConvert.DeserializeObject<PropertyMaterialInk>(color.MaterialProperties);
                    colorDto.CoveragePercentage = materialProperty?.PercentCoverage ?? 0;
                    printDto.Colors.Add(colorDto);
                }
                product.Printing.Print.Add(printDto);
            }

        }
        product.Printing.TotalColours = product.Printing.Print.Sum(p => p.NumberOfColors);

    }

    private void MapMaterialToProduct(ProductDto product, Product p, Dictionary<int, double> Dims, ProductRevision productRevision)
    {
        product.Material = new MaterialDto();
        product.Material.Board = new BoardDto();
        if (productRevision.Material == null)
            productRevision.Material = dbContext.Materials.FirstOrDefault(pm => pm.MaterialLink == productRevision.MaterialGradeLink);
        product.Material.Board.Grade = productRevision.Material?.MaterialId;
        product.Material.Board.Dimentions = new BoardDimensionsDto();

        product.Material.Board.Dimentions.Width = getDimension(Dims, ProductDimension.DimensionParameter.SW);
        product.Material.Board.Dimentions.Length = getDimension(Dims, ProductDimension.DimensionParameter.SL);

        product.Material.Board.Layers = new List<LayerDto>();


        var materialId = productRevision.Material?.MaterialId;

        Grade grade = dbContext.Grades
            .Where(g => g.GradeId == materialId)
            .Include(g => g.Gradpaprs)
                .ThenInclude(sg => sg.PaperGrade)
            .FirstOrDefault();

        if (grade != null)
        {
            int Sequence = 1;
            // Assuming StationPaperGrades has a property like 'Items' or similar that is enumerable
            for (int i = 0; i < Grade.MAX_NUMBER_OF_STATIONS; i++)
            {
                var layer = grade.StationPaperGrades[i].FirstOrDefault(g => g.UsageType == GradeUsageType.Liner);
                if (layer == null)
                    continue;

                if (layer.PaperGrade != null)
                {
                    var medium = grade.StationPaperGrades[i].FirstOrDefault(g => g.UsageType == GradeUsageType.Medium);
                    if (medium != null && medium.PaperGrade != null)
                    {
                        Flute flute = null;
                        if (medium.FluteLink != null)
                        {
                            LayerDto layerDto1 = new LayerDto();
                            layerDto1.Liner = medium.PaperGrade.PaperGradeId;

                            flute = dbContext.Flutes.FirstOrDefault(f => f.UniqueID == layer.FluteLink);
                            layerDto1.Flute = flute?.ID?.ToString();
                            layerDto1.Sequence = Sequence++;
                            product.Material.Board.Layers.Add(layerDto1);
                        }
                    }


                    LayerDto layerDto = new LayerDto();
                    layerDto.Liner = layer?.PaperGrade?.PaperGradeId ?? string.Empty;

                    layerDto.Sequence = Sequence++;
                    product.Material.Board.Layers.Add(layerDto);



                }
            }
        }

        product.Material.Board.Scores = new List<ScoreDto>();
        var ScoreDims = productRevision.GetProductDimensions().Where(pd =>
                    pd.DimensionId == (int)ProductDimension.DimensionParameter.WS ||
                    pd.DimensionId == (int)ProductDimension.DimensionParameter.AS).OrderBy(pd => pd.DimensionId).ThenBy(pd => pd.Sequence);


        foreach (var score in ScoreDims)
        {
            ScoreDto scoreDto = new ScoreDto();
            scoreDto.Position = ConvertDimensionDictionaryToUserUOM(score.Value, score.DimensionId.ToString());
            scoreDto.Type = score.Score.ScoreCode; 
            scoreDto.Direction = score.DimensionId == (int)ProductDimension.DimensionParameter.WS ? "With Corrugation" : "Against Corrugation";
            scoreDto.Sequence = score.Sequence;
            product.Material.Board.Scores.Add(scoreDto);
        }

    }


    public string ConvertDimensionDictionaryToUserUOM(double dvalue, string dkey)
    {
        var retVal = "";

        if (dkey == ProductDimension.DimensionParameter.BH.ToString())
        {
            if (UnitConversion.UnitSystemSetting == Units.UnitSystems.Metric)
            {
                int tenMultiple = UnitConversion.GetPowerOfTenMultiple();
                double value = dvalue * tenMultiple;
                retVal =
                              ProductDimension.DimensionRequireConversion(dkey) ?
                              Convert.ToString(Convert.ToDouble(UnitConversion.ConvertToUserDisplay(value, dkey == ProductDimension.DimensionParameter.DT.ToString() ?
                              Units.UnitDataTypes.WEIGHT_SMALL :
                              Units.UnitDataTypes.BOARD_DIMENSION)) / tenMultiple) :
                              dvalue.ToString();
            }
            else
            {
                retVal =
                              ProductDimension.DimensionRequireConversion(dkey) ?
                              UnitConversion.ConvertToUserDisplay(dvalue, dkey == ProductDimension.DimensionParameter.DT.ToString() ?
                              Units.UnitDataTypes.WEIGHT_SMALL :
                              Units.UnitDataTypes.BOARD_DIMENSION) : dvalue.ToString();
            }
        }
        else
        {
            retVal =
                               ProductDimension.DimensionRequireConversion(dkey) ?
                               UnitConversion.ConvertToUserDisplay(dvalue, dkey == ProductDimension.DimensionParameter.DT.ToString() ?
                               Units.UnitDataTypes.WEIGHT_SMALL :
                               Units.UnitDataTypes.BOARD_DIMENSION) :
                               dvalue.ToString();
        }
        return retVal;
    }

    private ItemSpecQuantityDto getDimension(Dictionary<int, double> values, ProductDimension.DimensionParameter dimensionID)
    {
        double value;

        var UOM = ProductDimension.DimensionRequireConversion(dimensionID) ?
            Units.UnitDataTypes.BOARD_DIMENSION : Units.UnitDataTypes.FLOAT;

        if (values.TryGetValue((int)dimensionID, out value))
        {
            return new ItemSpecQuantityDto()
            {
                Quantity = UnitConversion.ConvertToUserDisplay(value, UOM),
                UnitOfMeasure = unitSystem == UnitSystems.Imperial ? "in" : "mm",
            };
        }
        return null;
    }

    private void MapRevisionToItemSpecDto(ItemSpecDto ItemSpecDto, Product p, int productRevisionLink, int? estimateLink)
    {
        p.ProductRevisions.Where(r => r.ProductRevisionLink == productRevisionLink || productRevisionLink == 0)
            .OrderByDescending(r => r.RevisionNumber)
            .ToList().ForEach(revision => MapRevisionToItemSpecDto(ItemSpecDto, p, revision, estimateLink));


        // foreach (var revision in p.ProductRevisions)
        // {
        //     if (productRevisionLink != 0 && revision.ProductRevisionLink != productRevisionLink)
        //         continue;
        //     SpecificationDto spec = new SpecificationDto();
        //     spec.ID = revision.RevisionID;
        //     //spec.CustomerID = revision.Cust;
        //     spec.Number = revision.ProductRevisionLink;
        //     spec.Revision = revision.RevisionNumber;
        //     spec.Status = new CodeDescriptionDto()
        //     {
        //         Code = revision.Status.ToString(),
        //         Description = GetDescription(revision.Status)
        //     };
        //     spec.Customer = new ItemSpecCustomerDto()
        //     {
        //         CustID = p.Customer.CustID,
        //         Name = p.Customer.Name,
        //         CustomerLink = p.Customer.CustomerLink,
        //         ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, p.Customer.CustomerLink, CTIDBModel.ExternalCode.ExternalCodeTypes.CUSTOMER)
        //     };

        //     MapEstimateToItemSpecDto(spec, revision, estimateLink);

        //     ItemSpecDto.Specification.Add(spec);
        // }
    }

    private void MapRevisionToItemSpecDto(ItemSpecDto ItemSpecDto, Product p, ProductRevision revision, int? estimateLink)
    {
        SpecificationDto spec = new SpecificationDto();
        spec.ID = revision.RevisionId;
        //spec.CustomerID = revision.Cust;
        spec.Number = revision.ProductRevisionLink;
        spec.Revision = revision.RevisionNumber;
        //spec.CreationDate=revision.
        spec.Status = new CodeDescriptionDto()
        {
            Code = revision.Status.ToString(),
            Description = GetDescription(revision.Status)
        };
        spec.Customer = new ItemSpecCustomerDto()
        {
            CustID = p.Customer.CustId,
            Name = p.Customer.Name,
            CustomerLink = p.Customer.CustomerLink,
            ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, p.Customer.CustomerLink, ExternalCode.ExternalCodeTypes.CUSTOMER)
        };

        MapEstimateToItemSpecDto(spec, revision, estimateLink);

        ItemSpecDto.Specification.Add(spec);
    }

    private void MapEstimateToItemSpecDto(SpecificationDto spec, ProductRevision revision, int? estimateLink)
    {
        spec.Estimate = new List<EstimateDto>();

        if (revision.DeliverySpecs == null || !revision.DeliverySpecs.Any())
        {
            revision.DeliverySpecs = dbContext.DeliverySpecs
                .Where(ds => ds.ProductRevisionLink == revision.ProductRevisionLink)
                    .Include(ds => ds.Customer)
                        .ThenInclude(ds => ds.Addresses)
                // .Include(ds => ds.Estimates)
                //     .ThenInclude(e => e.EstimateRoutes)
                .ToList();

        }
        foreach (var deliverySpecs in revision.DeliverySpecs)
        {
            var estimateDto = CreateEstimateDto(deliverySpecs);
            spec.Estimate.Add(estimateDto);
            MapPalletisationToEstimateDto(estimateDto, deliverySpecs);
            MapEstimateQuantitiesToEstimateDto(revision, estimateDto, deliverySpecs, estimateLink);
        }
    }

    private EstimateDto CreateEstimateDto(DeliverySpec deliverySpecs)
    {

        return new EstimateDto
        {
            DeliverySpecLink = deliverySpecs.DeliverySpecLink,
            Currency = UnitConversion.getDefaultCurrency(),
            CustomerShipTo = new SOCustomerDto
            {
                CustID = deliverySpecs.Customer.CustId,
                Name = deliverySpecs.Customer.Name,
                CustomerLink = deliverySpecs.Customer.CustomerLink,
                ExternalID = PBS.Utilities.ExternalCodeHelper.GetExternalCodes(dbContext, deliverySpecs.Customer.CustomerLink, ExternalCode.ExternalCodeTypes.CUSTOMER),
                Address = getAddress(deliverySpecs.Customer, deliverySpecs.AddressLink)
            },
            Quantity = new List<EstimateQuantityDto>()
        };
    }

    private void MapEstimateQuantitiesToEstimateDto(ProductRevision revision, EstimateDto estimateDto, DeliverySpec deliverySpecs, int? estimateLink)
    {
        dbContext.Attach(deliverySpecs);
        dbContext.Entry(deliverySpecs).Collection(p => p.Estimates).Query().Include(r => r.EstimateRoutes).Include(p => p.EstimatePrices).Load();
        deliverySpecs.Estimates.Where(e => estimateLink == 0 || e.EstimateLink == estimateLink).ToList()
            .ForEach(estimate =>
            {
                var quantityDto = CreateEstimateQuantityDto(estimate);
                MapRoutesToEstimateQuantityDto(quantityDto, estimate, revision);
                estimateDto.Quantity.Add(quantityDto);
            });

    }

    private EstimateQuantityDto CreateEstimateQuantityDto(Estimate estimate)
    {
        var estimatePrice = estimate.EstimatePrice;
        //Load estimate.Costmodel if not already loaded
        if (estimate.CostModel == null)
        {
            dbContext.Entry(estimate).Reference(e => e.CostModel).Load();
        }
        //if estimate.CostModel != null, load CostModelGroup
        if (estimate.CostModel?.CostModelGroup == null)
        {
            dbContext.Entry(estimate.CostModel).Reference(cm => cm.CostModelGroup).Load();
        }



        return new EstimateQuantityDto
        {
            EstimateLink = estimate.EstimateLink,
            Quantity = estimate.Quantity,
            EstimateName = estimate.EstimateName,
            EffectiveDateStart = estimate.EffectiveDateStart,
            EffectiveDateEnd = estimate.EffectiveDateEnd,
            CostModelGroupName = estimate?.CostModel?.CostModelGroup?.CostModelGroupName ?? string.Empty,
            PricingStrategy = estimatePrice == null ? string.Empty : getPricingStrategyName(estimatePrice.PricingStrategy),
            PricingStrategyKey = estimatePrice == null ? 0 : estimatePrice.PricingStrategy,
            PriceFixed = estimatePrice?.PriceFixed,
            PriceVariable = estimatePrice?.PriceVariable,
            Price = estimatePrice?.PriceVariableTotal + estimatePrice?.PriceFixed,
            PriceUOM = "1000",
            CostUOM = "1000",
            Cost = estimate?.CostFixed + estimate?.CostVariable,
            PriceApprovedStatusKey = estimatePrice == null ? "NotPriced" : (estimate?.Status == (int)Estimate.EstimateStatus.PriceApproved) ?
                    "PriceApproved" : "PriceNotApproved",
            PriceApprovedStatus = estimate.Status,
            Routes = new List<RouteDto>()
        };
    }

    private void MapPalletisationToEstimateDto(EstimateDto estimateDto, DeliverySpec spec)
    {
        var unitizingProperty = spec?.UnitizingProperties;
        if (string.IsNullOrWhiteSpace(unitizingProperty))
        {
            estimateDto.Palletisation = new PalletisationDto();
            return;
        }
        estimateDto.Palletisation = ConvertToCorrectUom(JsonConvert.DeserializeObject<PalletisationDto>(unitizingProperty));
    }


    public PalletisationDto ConvertToCorrectUom(PalletisationDto property)
    {
        if (double.TryParse(property.Caliper.ToString(), CultureInfo.CurrentCulture, out var caliper))
            property.Caliper = caliper;

        if (double.TryParse(Units.DisplayAsUnit(UnitConversion.GetUOM(Units.UnitDataTypes.BOARD_DIMENSION), property.Length), CultureInfo.CurrentCulture, out var length))
            property.Length = length;

        if (double.TryParse(Units.DisplayAsUnit(UnitConversion.GetUOM(Units.UnitDataTypes.BOARD_DIMENSION), property.Width), CultureInfo.CurrentCulture, out var width))
            property.Width = width;

        if (double.TryParse(Units.DisplayAsUnit(UnitConversion.GetUOM(Units.UnitDataTypes.BOARD_DIMENSION), property.UnitHeight), CultureInfo.CurrentCulture, out var unitHeight))
            property.UnitHeight = unitHeight;
    
        if (double.TryParse(getDimensionString(UnitDataTypes.BOARD_DIMENSION, property.CalculatedMinUnderHang), CultureInfo.CurrentCulture, out var calculatedMinUnderHang))
            property.CalculatedMinUnderHang = calculatedMinUnderHang;

        if (double.TryParse(getDimensionString(UnitDataTypes.BOARD_DIMENSION, property.CalculatedMaxOverHang), CultureInfo.CurrentCulture, out var calculatedMaxOverHang))
            property.CalculatedMaxOverHang = calculatedMaxOverHang;

        if (double.TryParse(getDimensionString(UnitDataTypes.BOARD_DIMENSION, property.MinAllowedUnderHang), CultureInfo.CurrentCulture, out var minAllowedUnderHang))
            property.MinAllowedUnderHang = minAllowedUnderHang;

        if (double.TryParse(getDimensionString(UnitDataTypes.BOARD_DIMENSION, property.MaxAllowedOverHang), CultureInfo.CurrentCulture, out var maxAllowedOverHang))
            property.MaxAllowedOverHang = maxAllowedOverHang;
        return property;
    }
    private Func<Units.UnitDataTypes, double?, string> getDimensionString = (unitDataType, dimension) =>
    {
        if (dimension.HasValue)
        {
            if (dimension >= 0)
            {
                return Units.DisplayAsUnit(UnitConversion.GetUOM(Units.UnitDataTypes.BOARD_DIMENSION), dimension);
            }
            else
            {
                return string.Format("-{0}", Units.DisplayAsUnit(UnitConversion.GetUOM(Units.UnitDataTypes.BOARD_DIMENSION), dimension * -1));
            }
        }
        return string.Empty;
    };

    private void MapRoutesToEstimateQuantityDto(EstimateQuantityDto quantityDto, Estimate estimate, ProductRevision revision)
    {

        quantityDto.Routes = new List<RouteDto>();
        foreach (var route in estimate.EstimateRoutes)
        {
            RouteDto routeDto = new RouteDto();
            routeDto.Name = route.EstimateRouteName;


            routeDto.Cost = route.Cost;
            routeDto.CostPerThousand = route.CostPerThousand(estimate, revision);
            routeDto.CostPerArea = UnitConversion.ConvertToUserDisplay(route.CostPerArea(dbContext) * 1000, Units.UnitDataTypes.COST_PER_AREA_LARGE);

            routeDto.RouteUtilisationPercentage = route.Utilisation;

            routeDto.Machines = new List<SpecMachineDto>();

            int outputMaterialID = 0;
            double outputMaterialQty = 0;
            dbContext.Attach(route);
            dbContext.Entry(route).Collection(p => p.EstimateRouteMachines).Query().Include(r => r.Machine).Include(r => r.EstimateRouteMaterials).Load();

            foreach (var machine in route.EstimateRouteMachines)
            {
                int? machineType = machine.Machine != null ? machine.Machine.MachineType : (int?)null;
                MachType? machType = null;
                if (machineType.HasValue)
                {
                    machType = dbContext.MachTypes.FirstOrDefault(mt => mt.MachineType == machineType.Value);
                }

                SpecMachineDto machineDto = new SpecMachineDto();
                machineDto.Name = machine.Machine?.MachineDescription;
                machineDto.Type = machType?.TypeDescription;
                machineDto.SetTimeMins = (decimal)(machine.SetupTime ?? 0) / 60;
                machineDto.RunTimeMins = (decimal)(machine.RunDuration ?? 0) / 60;
                machineDto.TotalTime = machineDto.SetTimeMins + machineDto.RunTimeMins;
                machineDto.NumberIn = machine.QuantityIn;
                machineDto.NumberOut = machine.QuantityOut;
                machineDto.NumberUp = machine.NumberUp;
                machineDto.SetupWaste = machine.SetupWaste;
                machineDto.RunWaste = machine.RunWaste;
                machineDto.OutputProjectedWaste = machine.QuantityIn - machine.QuantityOut;
                machineDto.RunningCost = GetMachineRunningCost(machine.EstimateRouteMachineLink);

                machineDto.InputMaterials = new List<InputMaterialDto>();
                foreach (var inputMaterial in machine.EstimateRouteMaterials)
                {
                    InputMaterialDto inputMaterialDto = new InputMaterialDto();

                    var productMaterial = dbContext.ProductMaterials
                        .Include(pm => pm.Material)
                            .ThenInclude(m => m.MaterialType)
                        .FirstOrDefault(pm => pm.ProductMaterialLink == inputMaterial.ProductMaterialLink);
                    if (productMaterial != null)
                    {
                        inputMaterialDto.Type = productMaterial.Material?.MaterialType?.MaterialTypeName;
                        inputMaterialDto.ID = productMaterial.Material?.MaterialId;
                    }
                    inputMaterialDto.QtyRequired = inputMaterial.Quantity;
                    int? uomConstant = productMaterial.Material?.UsageUom;
                    if (uomConstant == null || uomConstant == 0)
                    {
                        uomConstant = productMaterial.Material?.MaterialType?.UsageUom;
                    }
                    if (uomConstant != null && ValidCostAndUsageUOMDictionary.TryGetValue(uomConstant.Value, out var consumpUOM))
                    {
                        inputMaterialDto.ConsumptionUOM = consumpUOM;
                    }
                    else
                    {
                        inputMaterialDto.ConsumptionUOM = null;
                    }

                    if (machine.QuantityOut != 0 && machine.QuantityOut< machine.QuantityIn)
                    {
                        inputMaterialDto.EstimatedWaste = inputMaterial.Quantity *
                        (1 - ((double)machine.QuantityOut / (double)machine.QuantityIn));
                    }
                    else
                    {
                        inputMaterialDto.EstimatedWaste = 0;
                    }
                    

                    if (uomConstant.HasValue && ValidCostAndUsageUOMDictionary.TryGetValue(uomConstant.Value, out var wasteUOM))
                    {
                        inputMaterialDto.WasteUOM = wasteUOM;
                    }
                    else
                    {
                        inputMaterialDto.WasteUOM = null;
                    }
                    machineDto.InputMaterials.Add(inputMaterialDto);
                }
                if (outputMaterialID > 0)
                {
                    InputMaterialDto inputMaterialDto = new InputMaterialDto();
                    inputMaterialDto.Type = "WIP FG";
                    inputMaterialDto.ID = outputMaterialID.ToString();
                    inputMaterialDto.QtyRequired = outputMaterialQty;
                    machineDto.InputMaterials.Add(inputMaterialDto);

                }


                machineDto.OutputMaterials = new List<OutputMaterialDto>();
                OutputMaterialDto outputMaterialDto = new OutputMaterialDto();
                outputMaterialDto.OutputMaterialID = machine.Sequence.ToString();
                outputMaterialID = machine.Sequence;
                outputMaterialDto.Type = "WIP FG";

                outputMaterialDto.Qty = machine.QuantityOut.ToString();
                outputMaterialQty = (double)machine.QuantityOut;
                var uomName = string.Empty;
                var firstEstimateRouteMaterial = machine.EstimateRouteMaterials.FirstOrDefault();
                int? usageUomlink;
                if (firstEstimateRouteMaterial != null)
                    usageUomlink = dbContext.ProductMaterials.Where(x => x.ProductMaterialLink == firstEstimateRouteMaterial.ProductMaterialLink).Include(x => x.Material).FirstOrDefault().Material?.UsageUom;
                else
                    usageUomlink = 0;
                if (usageUomlink != null && usageUomlink != 0)
                {
                    usageUomlink = dbContext.ProductMaterials.Where(x => x.ProductMaterialLink == firstEstimateRouteMaterial.ProductMaterialLink).Include(x => x.Material).FirstOrDefault().Material?.MaterialType?.UsageUom;
                }
                string consumptionUOM=null;
                if (usageUomlink !=null && !ValidCostAndUsageUOMDictionary.TryGetValue(usageUomlink, out  consumptionUOM))
                {
                    consumptionUOM = null;
                }
                outputMaterialDto.ConsumptionUOM = consumptionUOM;
                machineDto.OutputMaterials.Add(outputMaterialDto);
                MapMachineOperationsToMachineDto(machineDto, machine);
                routeDto.Machines.Add(machineDto);
            }
            quantityDto.Routes.Add(routeDto);
        }
    }

    public RunningCostDto GetMachineRunningCost(int estimateRouteMachineLink)
    {
        var allCostTypes = Enum.GetValues(typeof(CostModelGroup.CostTypes))
            .Cast<CostModelGroup.CostTypes>();

        var materialTypes = allCostTypes
            .Where(e => e.ToString().Contains("Material", StringComparison.OrdinalIgnoreCase)
                     || e.ToString().Contains("Paper", StringComparison.OrdinalIgnoreCase)
                     || e.ToString().Contains("Broke", StringComparison.OrdinalIgnoreCase)
                     || e.ToString().Contains("Starch", StringComparison.OrdinalIgnoreCase)
                     || e.ToString().Contains("Ink", StringComparison.OrdinalIgnoreCase))
            .Select(e => (int)e)
            .ToList();

        var laborTypes = allCostTypes
            .Where(e => e.ToString().Contains("Labor", StringComparison.OrdinalIgnoreCase))
            .Select(e => (int)e)
            .ToList();

        var overheadTypes = allCostTypes
            .Where(e => e.ToString().Contains("Overhead", StringComparison.OrdinalIgnoreCase)
            || e.ToString().Contains("OH", StringComparison.OrdinalIgnoreCase))
            .Select(e => (int)e)
            .ToList();

        
        var costSums = dbContext.EstimateRouteMachineCosts
            .Where(cost => cost.EstimateRouteMachineLink == estimateRouteMachineLink)
            .GroupBy(cost => 1) // Group all records into a single group
            .Select(g => new
            {
                TotalCost = g.Sum(c => (c.CostFixed ?? 0) + (c.CostVariable ?? 0)),
                MaterialCost = g.Sum(c => materialTypes.Contains(c.CostType) ? (c.CostFixed ?? 0) + (c.CostVariable ?? 0) : 0),
                LaborCost = g.Sum(c => laborTypes.Contains(c.CostType) ? (c.CostFixed ?? 0) + (c.CostVariable ?? 0) : 0),
                OverheadCost = g.Sum(c => overheadTypes.Contains(c.CostType) ? (c.CostFixed ?? 0) + (c.CostVariable ?? 0) : 0)
            })
            .FirstOrDefault();

        return new RunningCostDto
        {
            TotalCost = costSums?.TotalCost ?? 0,
            MaterialCost = costSums?.MaterialCost ?? 0,
            LaborCost = costSums?.LaborCost ?? 0,
            Overhead = costSums?.OverheadCost ?? 0
        };
    }


private static readonly Dictionary<int?, string> ValidCostAndUsageUOMDictionary = new Dictionary<int?, string>
    {
        { 14001, "Per Unit" },
        { 1, "Quantity" },
        { 4001, "metric tons" },
        { 4002, "kilograms" },
        { 4004, "kilograms per thousand of square meters" },
        { 12002, "kilograms" },
        { 1001, "thousands of square meters" },
        { 1002, "square meters" },
        { 2006, "1000 meters" },
        { 2002, "meters" },
        { 13001, "M Glue Line cm" },
        { 2001, "millimeters" },
        { 3001, "cubic meters" }
    };

    public static string UnitName(UnitDataTypes UnitType, bool longDescription)
    {
        return UnitNamePRC(UnitType, longDescription, GetUnitSystem());
    }

    private void MapMachineOperationsToMachineDto(SpecMachineDto machineDto, EstimateRouteMachine machine)
    {
        machineDto.Tools = new List<ToolDto>();

        machineDto.Operations = new List<string>();
        dbContext.Attach(machine);
        dbContext.Entry(machine).Collection(p => p.EstimateRouteMachineOperations).Query().Load();

        foreach (var operation in machine.EstimateRouteMachineOperations)
        {
            var op = dbContext.ProductOperations.Include(p => p.Pbsoperation).FirstOrDefault(o => o.ProductOperationLink == operation.ProductOperationLink);
            if (op != null)
            {
                machineDto.Operations.Add(op.Pbsoperation.OperationName);

                if (op.ProductToolings == null || !op.ProductToolings.Any())
                {

                    op.ProductToolings = dbContext.ProductToolings.Include(pt => pt.Tool)
                        .Where(pt => pt.ProductOperationLink == op.ProductOperationLink).ToList();
                }


                if (op.ProductToolings != null && op.ProductToolings.Count > 0 && op.ToolLink.GetValueOrDefault() > 0)
                {
                    var tool = dbContext.Tools.Where(t => t.ToolLink == op.ToolLink).Include(t => t.ToolType1)
                    .FirstOrDefault();
                    if (tool != null)
                    {
                        ToolDto toolDto = new ToolDto();
                        toolDto.ToolID = tool.ToolId.ToString();
                        toolDto.ToolType = tool.ToolType1.ToolTypeDescription;
                        toolDto.ToolStatus = new CodeDescriptionDto()
                        {
                            Code = tool.ToolStatus.ToString(),
                            Description = ((Tool.ToolStatuses)tool.ToolStatus).ToString()
                        };
                        machineDto.Tools.Add(toolDto);
                    }
                }
            }
        }

    }

    private double? GetMachineCost(EstimateRouteMachine RouteMachine)
    {
        var costs = (from cost in dbContext.EstimateRouteMachineCosts
                     join machine in dbContext.EstimateRouteMachines on cost.EstimateRouteMachineLink equals machine.EstimateRouteMachineLink
                     where machine.EstimateRouteLink == RouteMachine.EstimateRouteLink
                     select cost).ToList();
        if (costs == null || costs.Count == 0)
            return 0.0;
        return costs.Sum(m => m.CostFixed) + costs.Sum(m => m.CostVariable);



        //machine.EstimateRouteMachineCosts.Sum(m => m.CostFixed) + machine.EstimateRouteMachineCosts.Sum(m => m.CostVariable),

    }

    private double? GetMaterialCost(EstimateRouteMachine RouteMachine)
    {
        var costs = dbContext.EstimateRouteMaterialCosts
        .Where(materialCost => dbContext.EstimateRouteMaterials
            .Where(material => dbContext.EstimateRouteMachines
                .Where(machine => machine.EstimateRouteLink == RouteMachine.EstimateRouteLink)
                .Select(machine => machine.EstimateRouteMachineLink)
                .Contains(material.EstimateRouteMachineLink))
            .Select(material => material.EstimateRouteMaterialLink)
            .Contains(materialCost.EstimateRouteMaterialLink))
        .ToList();
        if (costs == null || costs.Count == 0)
            return 0.0;
        return costs.Sum(m => m.CostFixed) + costs.Sum(m => m.CostVariable);
    }

    // private List<ReportCost> CostModel(Estimate estimate)
    // {
    //     int businessDiscountLink = 0;
    //     int volumeDiscountLink = 0;
    //     double priceFixed = estimate.EstimatePrice?.PriceFixed ?? 0.0;
    //     double priceVariable = estimate.EstimatePrice?.PriceVariable ?? 0.0;

    //     //get all prices from group and add to cost table
    //     var allCosts = new List<ReportCost>();

    //     var exchageRate = estimate.ExchangeRate;
    //     var curSuymbol = estimate.Customer?.Currency?.CurrSymbol;

    //     if (estimate.EstimatePrice == null) //single quantity
    //     {

    //         var costs = estimate.GetReportCost(dbContext,
    //             priceFixed, priceVariable, businessDiscountLink, volumeDiscountLink);
    //         foreach (var c in costs)
    //         {
    //             c.EstimatePriceLink = 0;
    //             c.PriceFixed = priceFixed;
    //             c.PriceVariable = priceVariable;
    //             c.PricingStrategyLimit = estimate.PricedQuantity.GetValueOrDefault();
    //             c.PricingStrategyLimitFrom = c.PricingStrategyLimit;
    //             c.LocalCurrencyRateRatio = exchageRate;
    //             c.LocalCurrSymbol = curSuymbol;
    //             allCosts.Add(c);
    //         }
    //     }
    //     else  //multiple quantities
    //     {
    //         var estimatePrices = estimate.EstimatePrice.GetPricesFromSameGroup();
    //         foreach (EstimatePrice ep in estimatePrices)
    //         {
    //             var costs = ep.Estimate.GetReportCost(dbContext, businessDiscountLink, volumeDiscountLink);
    //             foreach (var c in costs)
    //             {
    //                 c.EstimatePriceLink = ep.EstimatePriceLink;
    //                 c.PriceFixed = ep.PriceFixed.GetValueOrDefault();
    //                 c.PriceVariable = ep.PriceVariable.GetValueOrDefault();
    //                 c.PricingStrategyLimit = ep.PricingStrategyLimit.GetValueOrDefault();
    //                 if (c.PricingStrategyLimit == 0)
    //                     c.PricingStrategyLimit = ep.Estimate.PricedQuantity.GetValueOrDefault();
    //                 c.PricingStrategyLimitFrom = (int)ep.PricingStrategyLimitFrom.GetValueOrDefault();
    //                 c.LocalCurrencyRateRatio = exchageRate;
    //                 c.LocalCurrSymbol = curSuymbol;
    //                 allCosts.Add(c);
    //             }
    //         }
    //     }
    //     return allCosts;
    // }

    private string getPricingStrategyName(int priceStrategy)
    {
        if (Enum.IsDefined(typeof(EstimatePrice.PricingStrategyEnum), priceStrategy))
            return ((EstimatePrice.PricingStrategyEnum)priceStrategy).ToString();

        return EstimatePrice.PricingStrategyEnum.Any.ToString(); // default fallback
    }

    public string GetDescription(int value)
    {
        var type = typeof(ProductRevisionStatus);
        var field = type.GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .FirstOrDefault(f => (int)f.GetRawConstantValue() == value);
        return field?.Name ?? "Unknown";
    }

    public class ProductRevisionStatus
    {
        public const int None = 0;
        public const int Estimateble = 1;
        public const int Estimated = 2;
        public const int Manufacturable = 3;
        public const int ApproveCreateOrder = 4;
    }


}