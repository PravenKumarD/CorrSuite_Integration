using System.Diagnostics;
using System.Globalization;
using AutoMapper;
using corr.ctidb.dbcontext;
using corr.integration.common.model;
using corr.integration.ctidb.model;
using corr.integration.domain;
using CTI.RollStockManagementService.Utilities;
using Microsoft.EntityFrameworkCore;

namespace corr.integration.infrastructure.ctidbrepo;

public class RollStockRepo : ImportBaseRepo, IRollStockRepo
{
    private static class RollStockConstants
    {
        public const int ShipmentReceivedStatus = 1;
        public const int ShipmentInTransitStatus = 0;
        public const int ShipmentEdiError = -10;
        public const int ShipmentEdiShipment = -5;
        public const int ShipmentReceived = 1;
        public const int ShipmentUnloading = 2;
        public const int ShipmentQueued = 3;
        public const int DefaultSupplierLink = -100;
        public const string ErrorNoASN = "No ASN data provided.";
        public const string ErrorShipmentIdRequired = "Shipment ID is required.";
        public const string ErrorNoShipmentOrSupplier = "No shipment or supplier data provided.";
        public const string ErrorSupplierCodeRequired = "Supplier code is required.";
        public const string ErrorSupplierNotFound = "Supplier not found.";
        public const string ErrorNoBillToCustomer = "No Bill To Customer data provided.";
        public const string ErrorBillToCustomerIdRequired = "Bill To Customer ID is required.";
        public const string ErrorBillToCustomerNotFound = "Bill To Customer not found.";
        public const string ErrorNoShipToCustomer = "No Ship To Customer data provided.";
        public const string ErrorShipToCustomerIdRequired = "Ship To Customer ID is required.";
        public const string ErrorShipToCustomerNotFound = "Ship To Customer not found.";
        public const string ErrorNoPurchaseOrders = "No Purchase Orders provided.";
        public const string ErrorPurchaseOrderNumberRequired = "Purchase Order number is required.";
        public const string ErrorNoPurchaseOrderLines = "No Purchase Order lines provided.";
        public const string ErrorItemDimensionsRequired = "Item dimensions and weight are required.";
        public const string ErrorShipDateRequired = "Ship Date and Order Date are required.";
        public const string ErrorGrossWeightRequired = "Total Gross Weight and Gross Volume are required.";
        public const string AutoCreatePOSetting = "Roll Receipt;Create PO Automatically If Non-Existent At Time Of ASN Creation";
    }

    public double DuplicatedShipmentCutOffDays { get; private set; }
    public bool RollstockOnCreationRollIDAndVendorRollIDAcceptFromHostEnabled { get; private set; }
    public object RollstockOnCreationRollIDPrefix { get; private set; }

    private readonly CorrDataDbContext dbContext;
    private readonly IMapper _mapper;
    public RollStockRepo(CorrDataDbContext ctiDbContext, IMapper mapper) : base(ctiDbContext)
    {
        dbContext = ctiDbContext;
        _mapper = mapper;
    }

    public Task<ResponsePayload> RollStockReceipt(ASNRootDto aSNRootDto)
    {

        if (aSNRootDto == null)
        {
            ReportError("ASNRootDto", RollStockConstants.ErrorNoASN, "RollStockReceipt");
            return Task.FromResult(responsePayload);
        }

        var rsConfig = new RollStockConfiguration(dbContext);

        foreach (ASNDto asn in aSNRootDto.ASN)
        {
            var result = ValidateASN(asn, rsConfig);
            if (result != null && result.IsError)
            {
                result.data = aSNRootDto;
                return Task.FromResult(result);
            }
        }


        foreach (ASNDto asn in aSNRootDto.ASN)
        {
            // Validate ASN
            var validationError = ValidateASN(asn, rsConfig);
            if (validationError != null && validationError.IsError)
            {
                validationError.data = aSNRootDto;
                return Task.FromResult(validationError);
            }

            RollRcptHead shipment = GetShipment(asn);

            foreach (var po in asn.PurchaseOrder)
            {
                RollPohead? rollPOHead = dbContext.RollPoheads
                    .Where(i => i.PoIdent == po.PONumber && i.SupplierLink == shipment.SupplierLink)
                    .FirstOrDefault();

                if (rollPOHead == null && rsConfig.AutoCreatePOSetting)
                {
                    // Create a new PO if it does not exist and auto-create setting is enabled
                    rollPOHead = RollPohead.Create(dbContext);
                    rollPOHead.PoIdent = po.PONumber;
                    rollPOHead.SupplierLink = shipment.SupplierLink;
                    rollPOHead.Podate = DateTime.Now;
                    rollPOHead.CloseDate = DateTime.Now.AddDays(180);
                    rollPOHead.Status = 0; // Assuming 0 means open
                    Customer? ShipToCust = dbContext.Customers
                        .Where(i => i.CustId == asn.Customer.CustID)
                        .FirstOrDefault();
                    rollPOHead.ShipToLink = ShipToCust?.CustomerLink ?? 0; // Default to -1 if not set
                    Customer? BillToCust = dbContext.Customers
                        .Where(i => i.CustId == asn.Customer.CustID)
                        .FirstOrDefault();
                    rollPOHead.BillToLink = BillToCust?.CustomerLink ?? 0; // Default to -1 if not set
                    rollPOHead.DueDate = DateTime.Now;

                    foreach (var poline in po.Lines)
                    {
                        RollPoline rollPOLine = RollPoline.Create(dbContext);
                        rollPOLine.RollPolink = rollPOHead.RollPolink;
                        rollPOLine.PolineNumber = poline.LineNumber;


                        Grade? grade = dbContext.Grades
                            .Where(i => i.GradeId == poline.ProductGradeCode)
                            .FirstOrDefault() ?? dbContext.Grades.FirstOrDefault(i => i.GradeLink == Grade.DEFAULT_PAPER_GRADE_LINK);

                        rollPOLine.GradeLink = grade?.GradeLink ?? Grade.DEFAULT_PAPER_GRADE_LINK;
                        rollPOLine.Width = UnitConversion.ConvertToMetric(poline.ItemWidth.UnitOfMeasure, poline.ItemWidth.Quantity);
                        rollPOLine.RollQtyOrdered = 1;
                        rollPOLine.RollQtyTrans = 1;

                        RollstockPrice? rollstockPrice = dbContext.RollstockPrices
                            .Where(i => i.PaperGradeLink == rollPOLine.GradeLink && i.PlantLink == shipment.PlantLink)
                            .FirstOrDefault();
                        rollPOLine.PricePerSqmeter = rollstockPrice?.PriceOfRolls ?? 0;
                        rollPOLine.WeightOrdered = UnitConversion.ConvertToMetric(poline.ItemGrossWeight.UnitOfMeasure, poline.ItemGrossWeight.Quantity);
                        // Add the new line to the PO
                        dbContext.RollPolines.Add(rollPOLine);
                    }
                    dbContext.RollPoheads.Add(rollPOHead);
                }

                if (rollPOHead != null)
                {
                    foreach (var poline in po.Lines)
                    {
                        RollPoline? rollPOLine = dbContext.RollPolines
                            .Where(i => i.PolineNumber == poline.LineNumber && i.RollPolink == rollPOHead.RollPolink)
                            .FirstOrDefault();

                        if (rollPOLine == null)
                        {
                            //fetch from local
                            rollPOLine = dbContext.RollPolines.Local
                            .Where(i => i.PolineNumber == poline.LineNumber && i.RollPolink == rollPOHead.RollPolink)
                            .FirstOrDefault();
                        }

                        if (rollPOLine != null)
                        {

                            string RollIdentr = "";
                            string SuppIdent = "";

                            if (rsConfig.RollstockOnCreationRollIDAndVendorRollIDAcceptFromHostEnabled == true)
                            {
                                if (!string.IsNullOrEmpty(poline.RollSerialNumber))
                                {

                                    var existRoll = dbContext.RollInventories.FirstOrDefault(i => i.RollIdentr.ToUpper() == poline.RollSerialNumber.ToUpper());
                                    if (existRoll != null)
                                    {
                                        var msg = string.Format("Rejected : roll.ERPRollID={0} is already exist ! {1}", poline.RollSerialNumber, System.Environment.NewLine);
                                        //responses.Add(new RollStockDataObjects.Response.CTIResponse { Message = msg });
                                        continue;
                                    }
                                }

                                RollIdentr = string.IsNullOrEmpty(poline.RollSerialNumber) ? GenerateInternalRollID(rsConfig) : poline.RollSerialNumber;
                                SuppIdent = string.IsNullOrEmpty(poline.VendorRollID) ? poline.RollSerialNumber : poline.VendorRollID;
                            }
                            else
                            {
                                if (rsConfig.RollstockOnCreationAssignInternalRollID == true)
                                {
                                    RollIdentr = GenerateInternalRollID(rsConfig);
                                    SuppIdent = poline.RollSerialNumber;
                                }
                                else
                                {
                                    RollIdentr = poline.RollSerialNumber;
                                    SuppIdent = RollIdentr;
                                }
                            }

                            var existingRoll = dbContext.RollInventories
                                .Where(i => i.Shipmentlink == shipment.RollRcptLink && i.SuppIdent == SuppIdent && i.RollPolink == rollPOHead.RollPolink)
                                .FirstOrDefault();
                            if (existingRoll != null)
                            {
                                // If the roll already exists, we can skip creating a new one
                                continue;
                            }

                            var dbRoll = RollInventory.Create(dbContext);

                            dbRoll.RollIdentr = string.IsNullOrEmpty(RollIdentr) ? GenerateInternalRollID(rsConfig) : RollIdentr;
                            dbRoll.SuppIdent = SuppIdent;

                            dbRoll.Rollstand = -1;
                            dbRoll.PaperGradeLink = rollPOLine.GradeLink;

                            dbRoll.Width = rsConfig.RollstockOnCreationRoundWidth ?
                                System.Math.Round(UnitConversion.ConvertToMetric(poline.ItemWidth.UnitOfMeasure, poline.ItemWidth.Quantity), 3)
                                : UnitConversion.ConvertToMetric(poline.ItemWidth.UnitOfMeasure, poline.ItemWidth.Quantity);

                            dbRoll.Lineal = UnitConversion.ConvertToMetric(poline.ItemLength.UnitOfMeasure, poline.ItemLength.Quantity);


                            dbRoll.Diameter = rsConfig.UseAlwaysDefaultDiameter || poline.ItemDiameter == null || poline.ItemDiameter.Quantity == 0 ?
                                rsConfig.DefaultDiameter : UnitConversion.ConvertToMetric(poline.ItemDiameter.UnitOfMeasure, poline.ItemDiameter.Quantity);

                            dbRoll.Weight = UnitConversion.ConvertToMetric(poline.ItemGrossWeight.UnitOfMeasure, poline.ItemGrossWeight.Quantity);

                            shipment.TotalWeight = shipment.TotalWeight + dbRoll.Weight;
                            shipment.TotalLineal = shipment.TotalLineal + dbRoll.Lineal;

                            dbRoll.ProdDate = DateTime.Today;
                            dbRoll.OnHold = 0;
                            dbRoll.SuppName = asn.Supplier.Name;

                            shipment.NumberOfRolls = (short)(shipment.NumberOfRolls + 1);

                            dbRoll.RollStatus = CTIDBConstants.ROLLSTATUS_INROUTE;
                            PaperGrade? paperGrade = dbContext.PaperGrades.FirstOrDefault(i => i.PaperGradeLink == dbRoll.PaperGradeLink);
                            if (paperGrade != null)
                            {
                                dbRoll.WeightPerArea = paperGrade.WeightPerArea.HasValue ? paperGrade.WeightPerArea.Value : 0;
                                dbRoll.Color = paperGrade.Color;
                                dbRoll.Coating = paperGrade.Coatings;
                            }

                            //dbRoll.DataInt2301 = rollCertifacationTypes.FirstOrDefault(i => i.RollstockCertificationType1 == roll.RollCertificationType)?.RollstockCertificationTypeLink;

                            // dbRoll.DataStr2302 = roll.ContainerNumberLine;
                            // dbRoll.DataStr2303 = roll.OriginalSupplierName;
                            // dbRoll.DataStr2304 = roll.UnwindDirection;
                            // dbRoll.DataStr2305 = roll.MaterialCode;


                            dbRoll.LinealInit = dbRoll.Lineal;
                            dbRoll.WeightInit = dbRoll.Weight;
                            dbRoll.DiameterInit = dbRoll.Diameter;
                            //dbRoll.MillGrade = roll.MillGradeID;
                            dbRoll.Shipmentlink = shipment.RollRcptLink;
                            dbRoll.ShipmentId = shipment.ShipmentId;
                            //dbRoll.HostRollID = roll.ERPRollID;


                            dbRoll.Splices = -1;
                            dbRoll.Moisture = 0;
                            dbRoll.UsageCode = -1;
                            dbRoll.DamageCode = 0;
                            dbRoll.DamageSourceCode = 0;
                            dbRoll.DeletionCode = -1;
                            dbRoll.DeleteTransLink = -1;
                            dbRoll.RollUsages = 0;
                            dbRoll.RollUnarchived = 0;
                            dbRoll.UsageBeforeReceived = 0;
                            dbRoll.ExportedToController = 0;
                            dbRoll.ReportedLineal = 0;
                            dbRoll.TagPrinted = 0;
                            dbRoll.WpatoleranceCheckFlag = 0;
                            dbRoll.MountingVerifiedFlag = 0;
                            dbRoll.DeletedFlag = 0;
                            dbRoll.ArchiveFlag = 0;



                            dbRoll.RollPolink = rollPOHead.RollPolink;
                            dbRoll.RollPolineLink = rollPOLine?.RollPoline1;


                            var defaultWarehouse = dbContext.Warehouses.Where(i => i.DefaultWarehouseFlag == 1).FirstOrDefault();
                            dbRoll.WarehouseLink = defaultWarehouse?.WarehouseLink;
                            dbRoll.LocationCode = defaultWarehouse?.DefaultLocationLink;
                            shipment.PlantLink = shipment.PlantLink ?? defaultWarehouse?.PlantLink;
                            shipment.AsnreceivedWarehouseLink = shipment.AsnreceivedWarehouseLink ?? defaultWarehouse?.WarehouseLink;


                            dbContext.RollInventories.Add(dbRoll);

                            // int newLink = GetNewLink(dbCon, "REVISIONHISTORY");
                            // var eventNotes = string.Format(@"{0},{1},{2},{3},{4},{5},{6},{7},{8},{9}"
                            //                               , dbRoll.Roll_Identr, dbRoll.PaperGrade.PaperGradeID, dbRoll.RollStatus, dbRoll.Width, dbRoll.Diameter
                            //                               , dbRoll.Lineal, dbRoll.Weight, dbRoll.DiameterInit, dbRoll.LinealInit, dbRoll.WeightInit);
                            // var newRevisionHistory = NewRevisionHistory(newLink, 1, 1014, rsConfig.NodeLink, eventNotes, dbRoll);
                            // ctx.RevisionHistories.Add(newRevisionHistory);
                        }

                    }

                    try
                    {
                        asn.Errors.AddRange(dbContext.ValidateStringLengths());
                        if (asn.Errors.Count > 0)
                        {
                            asn.ActionCode = CBSAPIStringConstants.Rejected;
                            ReportError("Validation", "String length validation failed.", "ASN");
                        }
                        else
                        {
                            asn.ActionCode = CBSAPIStringConstants.Accepted;
                            dbContext.SaveChanges();
                        }                        
                    }

                    catch (Exception ex)
                    {

                        asn.ActionCode = CBSAPIStringConstants.Rejected;
                        asn.Errors = new List<ModelError>();
                        asn.Errors.Add(new ModelError("Exception", ex.Message));
                        ReportError("Exception", ex.Message + ex.InnerException?.Message, "ASN");
                        
                    }

                }

                else
                {
                    // If the PO does not exist and auto-create setting is disabled, we can skip this PO
                    continue;
                }
                string GenerateInternalRollID(RollStockConfiguration rsConfig)
                {
                    var newRollID = string.Format("{0}{1}", RollstockOnCreationRollIDPrefix, dbContext.GetKey("ROLLIDUNIQ_GEN").ToString());
                    var dbExistRoll = dbContext.RollInventories.FirstOrDefault(i => i.RollIdentr == newRollID);
                    while (dbExistRoll != null)
                    {
                        newRollID = dbContext.GetKey("ROLLIDUNIQ_GEN").ToString();
                        dbExistRoll = dbContext.RollInventories.FirstOrDefault(i => i.RollIdentr == newRollID);
                    }
                    return newRollID;
                }
            }
        }

        responsePayload.data = aSNRootDto;
        return Task.FromResult(responsePayload);
    }

    private RollRcptHead GetShipment(ASNDto asn)
    {

        var supplier = dbContext.Suppliers.SingleOrDefault(s => s.SupplierId == asn.Supplier.SupplierCode);
        var shipment = dbContext.RollRcptHeads.Where(i => i.ShipmentId == asn.ShipmentID && i.SupplierLink == supplier.SupplierLink)
                                        .ToList()
                                        .OrderBy(i => i.RollRcptLink)
                                        .LastOrDefault();
        if (shipment == null)
        {
            shipment = CreateNewRollRcptHead(asn, supplier);
        }
        else
        {
            var shouldCreateNew = shipment.RcptStatus != RollStockConstants.ShipmentReceivedStatus &&
                (shipment.ShipDate ?? DateTime.MinValue).AddDays(DuplicatedShipmentCutOffDays) < asn.ShipDateTime;

            shipment = shouldCreateNew ? CreateNewRollRcptHead(asn, supplier) : shipment;
        }
        shipment.DataStr2301 = asn.WaybillNumber;
        shipment.DataStr2302 = asn.BOLNumber;
        shipment.DataStr2303 = asn.Carrier;
        shipment.DataStr2304 = asn.TrailerNumber;
        shipment.ShipDate = asn.ShipDateTime;
        shipment.ContainerNumb = asn.ContainerSealNumber;
        //shipment.ContainerType = asn.ShipMode;


        shipment.DataDt2301 = asn.ASNCreateDateTime;
        shipment.DataDt2302 = asn.EstimatedArrivalDateValue;

        shipment.RcptStatus = Convert.ToInt16(RollStockConstants.ShipmentInTransitStatus);

        return shipment;
    }

    private RollRcptHead CreateNewRollRcptHead(ASNDto asn, Supplier supplier)
    {
        RollRcptHead newObj = RollRcptHead.Create(dbContext);
        newObj.ShipmentId = asn.ShipmentID;
        newObj.SupplierLink = supplier.SupplierLink;

        newObj.RcptStatus = 0;
        newObj.ArchiveStatus = 0;
        newObj.ArchiveFlag = 0;
        newObj.ContainerInit = string.Empty;
        newObj.ContainerType = string.Empty;

        // var newRevisionHistoryLink = dbContext.GetKey("REVISIONHISTORY");
        // var newEventNotes = string.Join(",", rolls.Select(i => i.VendorRollID));
        // var newRevisionHistoryRollRcptHead = NewRevisionHistoryRollRcptHead(newRevisionHistoryLink, 1, 1015, conf.NodeLink, newEventNotes, newObj);
        // ctx.RevisionHistories.Add(newRevisionHistoryRollRcptHead);
        dbContext.RollRcptHeads.Add(newObj);
        return newObj;

    }

    private ResponsePayload ValidateASN(ASNDto asn, RollStockConfiguration rsConfig)
    {
        if (string.IsNullOrEmpty(asn.ShipmentID))
        {
            ReportError("ShipmentID", RollStockConstants.ErrorShipmentIdRequired, "ASN.ShipmentID");
            asn.ActionCode = CBSAPIStringConstants.Rejected;
            asn.Errors.Add(new ModelError("ShipmentID", RollStockConstants.ErrorShipmentIdRequired));
        }
        if (asn == null || asn.Supplier == null)
        {
            ReportError("Supplier", RollStockConstants.ErrorNoShipmentOrSupplier, "ASN.Supplier");
            asn.ActionCode = CBSAPIStringConstants.Rejected;
            asn.Errors.Add(new ModelError("Supplier", RollStockConstants.ErrorNoShipmentOrSupplier));

        }
        if (string.IsNullOrEmpty(asn.Supplier.SupplierCode))
        {
            ReportError("SupplierCode", RollStockConstants.ErrorSupplierCodeRequired, "ASN.Supplier.SupplierCode");
            asn.ActionCode = CBSAPIStringConstants.Rejected;
            asn.Errors.Add(new ModelError("SupplierCode", RollStockConstants.ErrorSupplierCodeRequired));
        }

        Supplier? dbSupplier = dbContext.Suppliers.SingleOrDefault(s => s.SupplierId == asn.Supplier.SupplierCode);

        if (dbSupplier == null)
        {
            ReportError("Supplier", RollStockConstants.ErrorSupplierNotFound, "ASN.Supplier.SupplierCode");
            asn.ActionCode = CBSAPIStringConstants.Rejected;
            asn.Errors.Add(new ModelError("Supplier", RollStockConstants.ErrorSupplierNotFound));

        }
        if (asn == null || asn.Customer == null)
        {
            ReportError("Customer", RollStockConstants.ErrorNoBillToCustomer, "ASN.Customer");
            asn.ActionCode = CBSAPIStringConstants.Rejected;
            asn.Errors.Add(new ModelError("Customer", RollStockConstants.ErrorNoBillToCustomer));
        }
        if (string.IsNullOrEmpty(asn.Customer.CustID))
        {
            ReportError("CustID", RollStockConstants.ErrorBillToCustomerIdRequired, "ASN.Customer");
            asn.ActionCode = CBSAPIStringConstants.Rejected;
            asn.Errors.Add(new ModelError("CustID", RollStockConstants.ErrorBillToCustomerIdRequired));
        }
        Customer? dbCustomer = dbContext.Customers.SingleOrDefault(c => c.CustId == asn.Customer.CustID && c.BillToLink == null);
        if (dbCustomer == null)
        {
            ReportError("Customer", RollStockConstants.ErrorBillToCustomerNotFound, "ASN.Customer.CustID");
            asn.ActionCode = CBSAPIStringConstants.Rejected;
            asn.Errors.Add(new ModelError("Customer", RollStockConstants.ErrorBillToCustomerNotFound));
        }
        if (asn == null || asn.ShipTo == null)
        {
            ReportError("ShipTo", RollStockConstants.ErrorNoShipToCustomer, "ASN.ShipTo");
            asn.ActionCode = CBSAPIStringConstants.Rejected;
            asn.Errors.Add(new ModelError("ShipTo", RollStockConstants.ErrorNoShipToCustomer));
        }
        if (string.IsNullOrEmpty(asn.ShipTo.CustID))
        {
            ReportError("ShipToCustID", RollStockConstants.ErrorShipToCustomerIdRequired, "ASN.ShipTo.CustID");
            asn.ActionCode = CBSAPIStringConstants.Rejected;
            asn.Errors.Add(new ModelError("ShipToCustID", RollStockConstants.ErrorShipToCustomerIdRequired));
        }
        Customer? dbShipToCustomer = dbContext.Customers.SingleOrDefault(c => c.CustId == asn.ShipTo.CustID && c.BillToLink != null);
        if (dbShipToCustomer == null)
        {
            ReportError("ShipToCustomer", RollStockConstants.ErrorShipToCustomerNotFound, "ASN.ShipTo.CustID");
            asn.ActionCode = CBSAPIStringConstants.Rejected;
            asn.Errors.Add(new ModelError("ShipToCustomer", RollStockConstants.ErrorShipToCustomerNotFound));
        }
        if (asn.PurchaseOrder == null || asn.PurchaseOrder.Count == 0)
        {
            ReportError("PurchaseOrder", RollStockConstants.ErrorNoPurchaseOrders, "PurchaseOrder");
            asn.ActionCode = CBSAPIStringConstants.Rejected;
            asn.Errors.Add(new ModelError("PurchaseOrder", RollStockConstants.ErrorNoPurchaseOrders));

        }
        foreach (var po in asn.PurchaseOrder)
        {
            if (string.IsNullOrEmpty(po.OrderNumber))
            {
                ReportError("PONumber", RollStockConstants.ErrorPurchaseOrderNumberRequired, "PurchaseOrder");
                po.ActionCode = CBSAPIStringConstants.Rejected;
                po.Errors.Add(new ModelError("PONumber", RollStockConstants.ErrorPurchaseOrderNumberRequired));
            }
            if (po.Lines == null || po.Lines.Count == 0)
            {
                ReportError("PurchaseOrderLines", RollStockConstants.ErrorNoPurchaseOrderLines, "PurchaseOrder.Lines");
                po.ActionCode = CBSAPIStringConstants.Rejected;
                po.Errors.Add(new ModelError("PurchaseOrderLines", RollStockConstants.ErrorNoPurchaseOrderLines));
            }
            foreach (var line in po.Lines)
            {
                if (line.ItemDiameter == null || line.ItemWidth == null || line.ItemLength == null || line.ItemGrossWeight == null)
                {
                    ReportError("ItemDimensions", RollStockConstants.ErrorItemDimensionsRequired, "PurchaseOrder.Lines.ItemDimensions");
                    line.ActionCode = CBSAPIStringConstants.Rejected;
                    line.Errors.Add(new ModelError("ItemDimensions", RollStockConstants.ErrorItemDimensionsRequired));
                }
            }

            //validateif po exist
            RollPohead? rollPOHead = dbContext.RollPoheads
                .Where(i => i.PoIdent == po.PONumber && i.SupplierLink == dbSupplier.SupplierLink)
                .FirstOrDefault();
            if (rollPOHead == null && !rsConfig.AutoCreatePOSetting)
            {
                ReportError("RollPohead", RollStockConstants.ErrorPurchaseOrderNumberRequired, "PurchaseOrder");
                po.ActionCode = CBSAPIStringConstants.Rejected;
                po.Errors.Add(new ModelError("RollPohead", RollStockConstants.ErrorPurchaseOrderNumberRequired));
            }

        }
        if (asn.ShipDateTime == null || asn.OrderDateTime == null)
        {
            ReportError("ShipDate", RollStockConstants.ErrorShipDateRequired, "ASN.ShipDateTime");
            asn.ActionCode = CBSAPIStringConstants.Rejected;
            asn.Errors.Add(new ModelError("ShipDate", RollStockConstants.ErrorShipDateRequired));
        }
        if (asn.TotalGrossWeight == null || asn.GrossVolume == null)
        {
            ReportError("GrossWeight", RollStockConstants.ErrorGrossWeightRequired, "ASN.TotalGrossWeight");
            asn.ActionCode = CBSAPIStringConstants.Rejected;
            asn.Errors.Add(new ModelError("GrossWeight", RollStockConstants.ErrorGrossWeightRequired));

        }
        return responsePayload; // No validation errors
    }

    internal class RollStockConfiguration : ImportBaseRepo
    {
        private readonly CorrDataDbContext dbContext;
        public RollStockConfiguration(CorrDataDbContext ctiDbContext) : base(ctiDbContext)
        {
            dbContext = ctiDbContext;
            try
            {
                RollstockShipmentASNGenerationPrefix = GetSetting("Roll Receipt;Shipment ID;Generation;Prefix");
                RollstockPurchasingPOGenerationPrefix = GetSetting("Rollstock Purchasing;PO Generation;Prefix");
                RollstockPurchasingPOGenerationMinNumericLength = string.IsNullOrEmpty(GetSetting("Rollstock Purchasing;PO Generation;Min Numeric Length")) ? 0 :
                    Convert.ToInt32(GetSetting("Rollstock Purchasing;PO Generation;Min Numeric Length"));
                RollstockShipmentASNGenerationMin = string.IsNullOrEmpty(GetSetting("Roll Receipt;Shipment ID;Generation;Min Numeric Length")) ? 0 :
                    Convert.ToInt32(GetSetting("Roll Receipt;Shipment ID;Generation;Min Numeric Length"));
                RollstockSalesPOGenerationMinNumericLength = string.IsNullOrEmpty(GetSetting("Rollstock Purchasing;PO Generation;Min Numeric Length")) ? 0 :
                    Convert.ToInt32(GetSetting("Rollstock Purchasing;PO Generation;Min Numeric Length"));
                RollstockSalesPOGenerationPrefix = GetSetting("Rollstock Sales;PO Generation;Prefix");
                RollstockOnCreationAssignInternalRollID = string.IsNullOrEmpty(GetSettingSystemWide("Rollstock;On Creation;Assign Internal Roll ID")) ? true :
                    Convert.ToBoolean(GetSettingSystemWide("Rollstock;On Creation;Assign Internal Roll ID"));
                RollstockOnCreationRollIDAndVendorRollIDAcceptFromHostEnabled = string.IsNullOrEmpty(GetSettingSystemWide("Rollstock Web Service;Roll ID And Vendor Roll ID;Accept From Host;Enabled")) ? false :
                    Convert.ToBoolean(GetSettingSystemWide("Rollstock Web Service;Roll ID And Vendor Roll ID;Accept From Host;Enabled"));
                RollstockOnCreationAllowNoneExistSupplier = string.IsNullOrEmpty(GetSettingSystemWide("Rollstock;On Creation;Allow None Exist Supplier")) ?
                   false : Convert.ToBoolean(GetSettingSystemWide("Rollstock;On Creation;Allow None Exist Supplier"));
                RollUsageGetAllRollsThatStartWithinPeriodEnabled = string.IsNullOrEmpty(GetSettingSystemWide("Rollstock Web Service;RollUsage Method;Get All Rolls That Start Within Period;Enabled")) ?
                    false : Convert.ToBoolean(GetSettingSystemWide("Rollstock Web Service;RollUsage Method;Get All Rolls That Start Within Period;Enabled"));
                WeightPerAreaFromPapergradeEnabled = string.IsNullOrEmpty(GetSettingSystemWide("Rollstock Web Service;RollUsage Method;Determine Weight Per Area From Papergrade;Enabled")) ?
                    false : Convert.ToBoolean(GetSettingSystemWide("Rollstock Web Service;RollUsage Method;Determine Weight Per Area From Papergrade;Enabled"));
                IncludesUnarchivedRolls = string.IsNullOrEmpty(GetSettingSystemWide("Rollstock Web Service;RollUsage Method;Includes Unarchived Rolls")) ?
                    true : Convert.ToBoolean(GetSettingSystemWide("Rollstock Web Service;RollUsage Method;Includes Unarchived Rolls"));
                RollstockOnCreationRollIDPrefix = GetSetting("Rollstock;On Creation;Roll ID;Prefix");
                RollstockOnCreationRoundWidth = string.IsNullOrEmpty(GetSetting("Rollstock;On Creation;Round Width")) ? false :
                    (GetSetting("Rollstock;On Creation;Round Width") == "1" ? true : false);

                DefaultDiameter = string.IsNullOrEmpty(GetGeneralSetting("Rollstock;Default Size Of Roll Diameter")) ? 1.4732 :
                    Convert.ToDouble(GetGeneralSetting("Rollstock;Default Size Of Roll Diameter"));

                DefaultCoreDiameter = string.IsNullOrEmpty(GetGeneralSetting("Rollstock;Default Size Of Roll Core")) ? 0.1016 :
                    Convert.ToDouble(GetGeneralSetting("Rollstock;Default Size Of Roll Core"));

                UseAlwaysDefaultCoreDiameter = string.IsNullOrEmpty(GetSettingSystemWide("Rollstock Web Service;CreateRollStock Method;Use always system default core diameter")) ?
                    false : Convert.ToBoolean(GetSettingSystemWide("Rollstock Web Service;CreateRollStock Method;Use always system default core diameter"));

                UseAlwaysDefaultDiameter = string.IsNullOrEmpty(GetSettingSystemWide("Rollstock Web Service;CreateRollStock Method;Use always system default diameter")) ?
                    false : Convert.ToBoolean(GetSettingSystemWide("Rollstock Web Service;CreateRollStock Method;Use always system default diameter"));

                GetReceivedMessageShipmentIDDelimiter = GetGeneralSetting("Rollstock Management Web Service;GetReceived Message;ShipmentID Delimiter");
                //ConsumptionMinimumDiameterThreshold = string.IsNullOrEmpty(GetGeneralSetting("Consumption;Minimum Roll Diameter Threshold")) ? 0.0 :
                //    Convert.ToDouble(GetGeneralSetting("Consumption;Minimum Roll Diameter Threshold"), CultureInfo.CurrentCulture);
                //var xx = Convert.ToDouble(Units.DisplayAsUnit(Units.UnitDataTypes.BOARD_DIMENSION, ConsumptionMinimumDiameterThreshold)).ToString(CultureInfo.InvariantCulture);

                var cmdthd = GetGeneralSetting("Consumption;Minimum Roll Diameter Threshold");
                cmdthd = string.IsNullOrEmpty(cmdthd) ? "0" : cmdthd;
                ConsumptionMinimumDiameterThreshold = Convert.ToDouble(cmdthd, CultureInfo.InvariantCulture);

                var cmlthd = GetGeneralSetting("Consumption;Minimum Lineal Threshold");
                cmlthd = string.IsNullOrEmpty(cmlthd) ? "0" : cmlthd;
                ConsumptionMinimumLinealThreshold = Convert.ToDouble(cmlthd, CultureInfo.InvariantCulture);

                HoldReasonForAwaitingLandedCosts = GetGeneralSetting("Rollstock Web Service;Hold Reason For Awaiting Landed Costs");
                UnitOfMeasureForPriceIsPerTon = string.IsNullOrEmpty(GetSettingSystemWide("Rollstock;Purchase Orders;Pricing Unit;Price Per Ton;Enabled")) ?
                    false : Convert.ToBoolean(GetSettingSystemWide("Rollstock;Purchase Orders;Pricing Unit;Price Per Ton;Enabled"));

                CreateRollStockMethodAllowDuplicateRoll = string.IsNullOrEmpty(GetSettingSystemWide("Rollstock Web Service;CreateRollStock Method;Allow Duplicate Roll")) ?
                    true : Convert.ToBoolean(GetSettingSystemWide("Rollstock Web Service;CreateRollStock Method;Allow Duplicate Roll"));

                var computerName = System.Environment.MachineName.ToUpper();
                var nodedef = dbContext.NodeDefs.FirstOrDefault(i => i.ComputerName.ToUpper() == computerName);
                NodeLink = nodedef != null ? nodedef.NodeLink : -1;

                UploadAfterReviewed = string.IsNullOrEmpty(GetSettingSystemWide("Integration;Rollstock Consumption;Export via BOD;Upload After Reviewed;Enabled")) ?
                    false : Convert.ToBoolean(GetSettingSystemWide("Integration;Rollstock Consumption;Export via BOD;Upload After Reviewed;Enabled"));

                UnsentRollConsumptionDetailsMaxRecordsReturn =
                    string.IsNullOrEmpty(GetGeneralSetting("Rollstock Management Web Service;GetUnsentConsumptionDetails Method;Max Records To Return")) ?
                    10 : Convert.ToInt32(GetGeneralSetting("Rollstock Management Web Service;GetUnsentConsumptionDetails Method;Max Records To Return"));

                DuplicatedShipmentCutOffDays =
                    string.IsNullOrEmpty(GetGeneralSetting("Integration;EDI ASN Import;Duplicated Shipment Cut Off Date;Days")) ?
                    10 : Convert.ToInt32(GetGeneralSetting("Integration;EDI ASN Import;Duplicated Shipment Cut Off Date;Days"));


                AutoCreatePOSetting = string.IsNullOrEmpty(GetSettingSystemWide(RollStockConstants.AutoCreatePOSetting)) ?
                    false : Convert.ToBoolean(GetSettingSystemWide(RollStockConstants.AutoCreatePOSetting));

            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("Error in RollStockConfiguration {0}", ex.Message));
            }
        }


        public string RollstockPurchasingPOGenerationPrefix { get; protected set; }
        public int RollstockPurchasingPOGenerationMinNumericLength { get; protected set; }
        public string RollstockShipmentASNGenerationPrefix { get; protected set; }
        public int RollstockShipmentASNGenerationMin { get; protected set; }

        public string RollstockSalesPOGenerationPrefix { get; protected set; }
        public int RollstockSalesPOGenerationMinNumericLength { get; protected set; }

        public bool RollstockOnCreationAssignInternalRollID { get; protected set; }
        public bool IncludesUnarchivedRolls { get; protected set; }

        public bool RollstockOnCreationRollIDAndVendorRollIDAcceptFromHostEnabled { get; protected set; }
        public bool RollUsageGetAllRollsThatStartWithinPeriodEnabled { get; protected set; }
        public bool WeightPerAreaFromPapergradeEnabled { get; protected set; }
        public bool RollstockOnCreationAllowNoneExistSupplier { get; protected set; }

        public bool RollstockOnCreationRoundWidth { get; protected set; }

        public string RollstockOnCreationRollIDPrefix { get; protected set; }

        public int NodeLink { get; protected set; }

        public double DefaultDiameter { get; protected set; }
        public double DefaultCoreDiameter { get; protected set; }
        public bool UseAlwaysDefaultDiameter { get; protected set; }
        public bool UseAlwaysDefaultCoreDiameter { get; protected set; }

        public string HoldReasonForAwaitingLandedCosts { get; protected set; }
        public bool UnitOfMeasureForPriceIsPerTon { get; protected set; }
        public bool CreateRollStockMethodAllowDuplicateRoll { get; protected set; }
        public double ConsumptionMinimumDiameterThreshold { get; protected set; }

        public double ConsumptionMinimumLinealThreshold { get; protected set; }
        public string GetReceivedMessageShipmentIDDelimiter { get; protected set; }

        public int UnsentRollConsumptionDetailsMaxRecordsReturn { get; protected set; }

        public bool UploadAfterReviewed { get; protected set; }
        public bool AutoCreatePOSetting { get; protected set; }

        public int DuplicatedShipmentCutOffDays { get; protected set; }

    }
    /// 'Roll Receipt;Create PO Automatically If Non-Existent At Time Of ASN Creation';
}