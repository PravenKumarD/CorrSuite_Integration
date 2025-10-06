using corr.ctidb.dbcontext;

namespace corr.integration.ctidb.model;

public partial class ConfigSetting
{
    public const int ProductGeneration_AutomaticGeneration_Enabled = 1;
    public const int ProductGeneration_Prefix = 2;
    public const int ProductGeneration_MinNumericLength = 3;
    public const int SalesGeneration_AutomaticGeneration_Enabled = 4;
    public const int SalesGeneration_Prefix = 5;
    public const int SalesGeneration_MinNumericLength = 6;
    public const int CustomerGeneration_AutomaticGeneration_Enabled = 7;
    public const int CustomerGeneration_Prefix = 8;
    public const int CustomerGeneration_MinNumericLength = 9;
    public const int QuotationGeneration_AutomaticGeneration_Enabled = 10;
    public const int QuotationGeneration_Prefix = 11;
    public const int QuotationGeneration_MinNumericLength = 12;
    public const int DefaultInkCoverage = 13;
    public const int InvoiceGeneration_AutomaticGeneration_Enabled = 14;
    public const int InvoiceGeneration_Prefix = 15;
    public const int InvoiceGeneration_MinNumericLength = 16;
    public const int POIdentGeneration_AutomaticGeneration_Enabled = 17;
    public const int POIdentGeneration_Prefix = 18;
    public const int POIdentGeneration_MinNumericLength = 19;

    public const int PurchasingApprovalProcessImplemented = 20;
    public const int TreatStorageAsWIP = 21;
    public const int DefaultExternalTagFormat = 22;

    public const int OrderHoldReasonWhenCustomerOnHold = 23;
    public const int CustomerHoldReasonWhenCustomerOnHold = 24;
    public const int DefaultSheetOrderProductStyleID = 25;

    public const int SheetOrder_CustomerInformation_IsEditable = 26;
    public const int SheetOrder_CustomerPO_IsEditable = 27;
    public const int SheetOrder_DueDateTime_IsEditable = 28;
    public const int SheetOrder_Quantity_IsEditable = 29;
    public const int SheetOrder_Grade_IsEditable = 30;
    public const int SheetOrder_Dimensions_IsEditable = 31;
    public const int SheetOrder_Scores_IsEditable = 32;
    public const int SheetOrder_AddDeleteAddon_IsEditable = 33;
    public const int SheetOrder_ModifiedPrice_IsEditable = 34;

    public const int ProductGeneration_AutoCalculateUnitizingEnabled = 35;

    public const int InterLink_MenuUrl = 36;
    public const int Default_Quantity_For_NewBusiness_Spec = 37;
    public const int Allow_To_Set_As_Manufacturable = 38;
    //public const int ThirdParty_App_Intergrated = 39;
    public const int BoardGradeNotesFormat = 40;
    public const int Allow_Any_ShipTo_Applies_To_All_Customers = 41;
    public const int Default_ProductStyle_MaterialToBuy = 42;
    public const int Limit_Capacity_By_Percent = 43;
    public const int Reservation_Cutoff = 44;
    public const int Available_Start_Cushion = 45;
    public const int Use_Accurate_Board_Estimate = 46;
    public const int Capacity_Warning_Percentage = 47;
    public const int Capacity_Full_Percentage = 48;
    public const int Enable_QuickQuotes_Flag = 49;
    public const int Estimate_CostBreakDown_CostPerTon_Column_Enable = 50;
    public const int ASN_Location = 51;
    public const int EDIIDFormat = 52;
    public const int Bypass_OrderOnHold_For_Credit = 53;
    public const int Add_Estimate_ToQuote_Without_Approve = 54;
    public const int Use_TemplateCustomer_DefaultValues = 55;
    public const int POReceiptEdit_DeletedLocation_For_Board = 56;
    public const int POReceiptEdit_DeletedLocation_For_Material = 57;
    public const int HoldOrders_ShowCreditColumnEnabled = 58;
    public const int OrderEntry_SalesLineBreakdownEnabled = 59;
    public const int OrderEntry_RequireBatchIDEnabled = 60;
    public const int InvoiceGeneration_FromBOLID_Enabled = 61;
    public const int CADIntegration_Enabled = 62;
    public const int ESKO_AE_Enabled = 63;
    public const int HotFolder_CADImage = 64;
    public const int HotFolder_MISCADXJDF = 65;
    public const int HotFolder_MISCADZIP = 66;
    public const int StockCountInventory_ItemIDFormator = 67;
    public const int AllowRepTypeForEcrm = 68;
    public const int StockCount_LostLocations = 69;
    public const int StockCount_WriteOffLocations = 70;
    public const int OrderEntry_AutoGenerateSalesOrderNo = 71;
    public const int InvoiceGeneration_CreditInvoiceGenerator_Enabled = 72;

    public const int ROGO_LOGIN_URL = 73;
    public const int Allow_Order_To_Be_Placed = 74;
    public const int CustomerID_Field_IsAllowedToEdit = 75;

    public const int MultiPlant_PricingMode = 76;
    public const int MultiPlant_ProductionPlant = 77;
    public const int MultiPlant_QuoteCosting = 78;
    public const int Customer_MandatoryCustomerFieldsForQuality = 79;

    public const int MultiField_BoardGrade_Search_Enabled = 81;
    public const int Default_ProductStyle_BuyOut = 82;
    public const int ShowGradeIdWithDescription = 83;
    public const int ShowSpecIdWithDeliverySpec = 84;



    public const int Machine_Loading_Report_Days_To_Look_Forward = 85;
    public const int Default_MaterialType_BuyOut = 86;

    public const int RS_RollID_As_VendorRollID = 87;
    public const int RS_RollID_Prefix = 88;
    public const int RS_Default_Diameter = 89;
    public const int RS_Default_Core_Diameter = 90;

    public const int Business_Spec_Cost_Report_Limit = 91;
    public const int RS_ASNRollReceipt_DisplayLineDueDate = 92;
    public const int Bottleneck_MachineLink = 93;
    public const int Backlog_SplitShiftOnDayBreak = 94;

    public const int RS_Supplier_RollID_Prefix = 95;

    public const int ShowGradeIdWithLegacyCode = 96;
    public const int PackingSpecificationFilePath = 97;
    public const int NumberFormatToResetGenerator = 98;
    public const int PBSReportLogoPath = 99;
    public const int RS_ASNRollReceipt_NewASNFlagEnabled = 100;
    public const int RS_ASNRollReceipt_WaitForApprovalEnabled = 101;
    public const int RS_ASNRollReceipt_WeightWarningPercent = 102;
    public const int RS_ASNRollReceipt_ExternalPOLineKeyEnabled = 103;
    public const int CBS_CommandTimeout_Settings_InSeconds = 104;
    public const int CBS_Allow_SecondaryPO_toUpdate_oneach_orderline = 105;
    public const int CBS_Windows_ActiveDirectory = 106;
    public const int RS_ASNRollReceipt_WeightBlockingPercent = 107;
    public const int CBS_ConfigFG_LastTransactionRead = 108;

    public const int Unitizing_UnapproveValidEstimatesOnUnitizingUpdate = 109;
    public const int AutomaticallyUpdateOrderDuedateOnReleaseHoldtoEarliestProducible = 110;
    public const int CBS_ConfigFG_DefaultPlantLinkToShipToOnImportCustomer = 111;
    public const int CBS_Config_AutoPopulateDueDate = 112;
    public const int CostModel_Configure_BOD_CostModelGroupRuleName = 113;
    public const int CBS_ConfigFG_DisableSinglePlantApproval = 114;
    public const int CBS_ConfigFG_EnableSpecificationSendToESKOButton = 115;
    public const int CBS_Config_DisableFlatPricing = 116;
    public const int CBS_Config_PreventOrderEntryWhenOrderedQuantityLessThanEstimateQuantity = 117;
    public const int CBS_Config_PercentageOfCorrugatorWaste = 118;
    public const int CBS_Config_PercentageOfConvertingWaste = 119;

    public const int CBS_Config_DefaultSearchInCBSUIToLikeSearch = 121;
    public const int CBS_Config_Auto_Acknowledge_Invoices = 122;

    public const int OrderHoldReasonForERPHold = 123;
    public const int EnforceGlobalDefaultsCheck = 124;
    public const int UseCustomerMergeModuleForBOD = 125;

    private static Dictionary<int, Object> _ConfigSettingsDictionary;
    public static Dictionary<int, Object> GetConfigSettingsDictionary(CorrDataDbContext context)
    {
        if (_ConfigSettingsDictionary == null)
        {
            InitConfigSettingsDictionary(context);
        }
        return _ConfigSettingsDictionary;
    }

    private static void InitConfigSettingsDictionary(CorrDataDbContext context)
    {
        _ConfigSettingsDictionary = new Dictionary<int, Object>();

        _ConfigSettingsDictionary[ProductGeneration_AutomaticGeneration_Enabled]
            = GetSetting(context, "Product Generation;Automatic Generation;Enabled", 0);
        _ConfigSettingsDictionary[ProductGeneration_Prefix]
            = GetSetting(context, "Product Generation;Prefix", String.Empty);
        _ConfigSettingsDictionary[ProductGeneration_MinNumericLength]
            = GetSetting(context, "Product Generation;Min Numeric Length", 0);

        _ConfigSettingsDictionary[SalesGeneration_AutomaticGeneration_Enabled]
            = GetSetting(context, "Sales Generation;Automatic Generation;Enabled", 0);
        _ConfigSettingsDictionary[SalesGeneration_Prefix]
            = GetSetting(context, "Sales Generation;Prefix", String.Empty);
        _ConfigSettingsDictionary[SalesGeneration_MinNumericLength]
            = GetSetting(context, "Sales Generation;Min Numeric Length", 0);

        _ConfigSettingsDictionary[POIdentGeneration_AutomaticGeneration_Enabled]
           = GetSetting(context, "POIdent Generation;Automatic Generation;Enabled", 0);
        _ConfigSettingsDictionary[POIdentGeneration_Prefix]
            = GetSetting(context, "POIdent Generation;Prefix", String.Empty);
        _ConfigSettingsDictionary[POIdentGeneration_MinNumericLength]
            = GetSetting(context, "POIdent Generation;Min Numeric Length", 0);

        _ConfigSettingsDictionary[CustomerGeneration_AutomaticGeneration_Enabled]
            = GetSetting(context, "Customer Generation;Automatic Generation;Enabled", 0);
        _ConfigSettingsDictionary[CustomerGeneration_Prefix]
            = GetSetting(context, "Customer Generation;Prefix", String.Empty);
        _ConfigSettingsDictionary[CustomerGeneration_MinNumericLength]
            = GetSetting(context, "Customer Generation;Min Numeric Length", 0);

        _ConfigSettingsDictionary[QuotationGeneration_AutomaticGeneration_Enabled]
            = GetSetting(context, "Quotation Generation;Automatic Generation;Enabled", 0);
        _ConfigSettingsDictionary[QuotationGeneration_Prefix]
            = GetSetting(context, "Quotation Generation;Prefix", String.Empty);
        _ConfigSettingsDictionary[QuotationGeneration_MinNumericLength]
            = GetSetting(context, "Quotation Generation;Min Numeric Length", 0);
        // _ConfigSettingsDictionary[DefaultInkCoverage]
        //     = ReconcileHelper.ConvertToCurrentCultureDouble(GetSetting(context, "PBS;Configuration;Material;Ink Coverage;Default Percentage Value", "0"));

        _ConfigSettingsDictionary[InvoiceGeneration_AutomaticGeneration_Enabled]
            = GetSetting(context, "Invoice Generation;Automatic Generation;Enabled", 0);
        _ConfigSettingsDictionary[InvoiceGeneration_Prefix]
            = GetSetting(context, "Invoice Generation;Prefix", String.Empty);
        _ConfigSettingsDictionary[InvoiceGeneration_MinNumericLength]
            = GetSetting(context, "Invoice Generation;Min Numeric Length", 0);

        _ConfigSettingsDictionary[PurchasingApprovalProcessImplemented]
            = GetSetting(context, "PBS;Purchasing;Approval Process Implemented", 0);
        _ConfigSettingsDictionary[TreatStorageAsWIP]
           = GetSetting(context, "Finished Goods Tracking;Treat Storage as WIP", 0);

        _ConfigSettingsDictionary[DefaultExternalTagFormat]
            = GetSetting(context, "Loadtags;Default External Tag Format", String.Empty);

        _ConfigSettingsDictionary[OrderHoldReasonWhenCustomerOnHold]
            = GetSetting(context, "Order Hold Reason When Customer OnHold", String.Empty);

        _ConfigSettingsDictionary[CustomerHoldReasonWhenCustomerOnHold]
           = GetSetting(context, "Customer Hold Reason When Customer OnHold", String.Empty);
        // _ConfigSettingsDictionary[DefaultSheetOrderProductStyleID]
        //    = GetSetting(context, "PBS;Ordering;Default SheetOrder ProductStyleID", ProductStyle.DEFAULT_SHEETORDER_PRODUCTSTYLEID);

        _ConfigSettingsDictionary[SheetOrder_CustomerInformation_IsEditable]
           = GetSetting(context, "PBS;Ordering;Edit SheetOrder;Grouping CustomerInformation", 0);
        _ConfigSettingsDictionary[SheetOrder_CustomerPO_IsEditable]
           = GetSetting(context, "PBS;Ordering;Edit SheetOrder;Grouping CustomerPO", 0);
        _ConfigSettingsDictionary[SheetOrder_DueDateTime_IsEditable]
           = GetSetting(context, "PBS;Ordering;Edit SheetOrder;Grouping DueDateTime", 0);
        _ConfigSettingsDictionary[SheetOrder_Quantity_IsEditable]
           = GetSetting(context, "PBS;Ordering;Edit SheetOrder;Grouping Quantity", 0);
        _ConfigSettingsDictionary[SheetOrder_Grade_IsEditable]
           = GetSetting(context, "PBS;Ordering;Edit SheetOrder;Grouping Grade", 0);
        _ConfigSettingsDictionary[SheetOrder_Dimensions_IsEditable]
           = GetSetting(context, "PBS;Ordering;Edit SheetOrder;Grouping Dimensions", 0);
        _ConfigSettingsDictionary[SheetOrder_Scores_IsEditable]
           = GetSetting(context, "PBS;Ordering;Edit SheetOrder;Grouping Scores", 0);
        _ConfigSettingsDictionary[SheetOrder_AddDeleteAddon_IsEditable]
           = GetSetting(context, "PBS;Ordering;Edit SheetOrder;Grouping AddDeleteAddon", 0);
        _ConfigSettingsDictionary[SheetOrder_ModifiedPrice_IsEditable]
           = GetSetting(context, "PBS;Ordering;Edit SheetOrder;Grouping ModifiedPrice", 0);
        _ConfigSettingsDictionary[ProductGeneration_AutoCalculateUnitizingEnabled]
            = GetSetting(context, "Product Generation;Auto Calculate Unitizing;Enabled", 0);
        _ConfigSettingsDictionary[InterLink_MenuUrl]
            = GetSetting(context, "Reports;Order Details;InterLink Location", string.Empty);
        _ConfigSettingsDictionary[Default_Quantity_For_NewBusiness_Spec]
            = GetSetting(context, "Product Generation;Default Quantity Value For New Business Spec", 0);
        _ConfigSettingsDictionary[Allow_To_Set_As_Manufacturable]
            = GetSetting(context, "Product Generation;Allow To Set As Manufacturable", 0);
        _ConfigSettingsDictionary[Allow_Order_To_Be_Placed]
            = GetSetting(context, "Product Generation;Allow Order To Be Placed", 0);
        _ConfigSettingsDictionary[BoardGradeNotesFormat] =
            GetSetting(context, "PBS;Board Grade Notes Format", string.Empty);
        _ConfigSettingsDictionary[Allow_Any_ShipTo_Applies_To_All_Customers]
            = GetSetting(context, "PBS;Ordering;Allow Any ShipTo Applies To All Customers", 0);
        // _ConfigSettingsDictionary[Default_ProductStyle_MaterialToBuy] =
        //     GetSetting(context, "PBS;Material Creation;Default ProductStyleID For Material To Buy", ProductStyle.DEFAULT_MATERIALTOBUY_PRODUCTSTYLEID);
        _ConfigSettingsDictionary[Limit_Capacity_By_Percent]
          = GetSetting(context, "General System Settings;Order Promising;Capacity Limit Percent", 0);
        _ConfigSettingsDictionary[Reservation_Cutoff]
           = GetSetting(context, "General System Settings;Order Promising;Reservation Cutoff", 24);
        _ConfigSettingsDictionary[Available_Start_Cushion]
            = GetSetting(context, "General System Settings;Order Promising;Available Start Cushion In Minutes", 0);
        _ConfigSettingsDictionary[Use_Accurate_Board_Estimate]
           = GetSetting(context, "InterLink .NET;Machine Loading Report;Use Accurate Board Estimate", -1);
        _ConfigSettingsDictionary[Capacity_Warning_Percentage]
           = GetSetting(context, "InterLink .NET;Machine Loading Report;Capacity Warning Percentage", 80);
        _ConfigSettingsDictionary[Capacity_Full_Percentage]
           = GetSetting(context, "InterLink .NET;Machine Loading Report;Capacity Full Percentage", 90);
        _ConfigSettingsDictionary[Enable_QuickQuotes_Flag]
            = GetSetting(context, "PBS;Enable QuickQuotes Flag", 1);
        _ConfigSettingsDictionary[Estimate_CostBreakDown_CostPerTon_Column_Enable]
           = GetSetting(context, "PBS;Configuration;Estimate;CostBreakDown CostPerTon Column Enabled", 0);
        _ConfigSettingsDictionary[ASN_Location]
                = GetSetting(context, "PBS;ASN Location", string.Empty);
        _ConfigSettingsDictionary[EDIIDFormat]
                = GetSetting(context, "PBS;EDIID Format", string.Empty);
        _ConfigSettingsDictionary[Bypass_OrderOnHold_For_Credit]
           = GetSetting(context, "PBS;Bypass OrderOnHold For Credit", 0);
        _ConfigSettingsDictionary[Add_Estimate_ToQuote_Without_Approve]
           = GetSetting(context, "PBS;Add Estimate to Quote without Approving", 0);
        _ConfigSettingsDictionary[Use_TemplateCustomer_DefaultValues]
         = GetSetting(context, "PBS;Use TemplateCustomer Default Values", 0);
        _ConfigSettingsDictionary[POReceiptEdit_DeletedLocation_For_Board]
         = GetSetting(context, "PBS;Configuration;Purchase Order Receipt;Deleted Location For Board", 0);
        _ConfigSettingsDictionary[POReceiptEdit_DeletedLocation_For_Material]
         = GetSetting(context, "PBS;Configuration;Purchase Order Receipt;Deleted Location For Material", 0);
        _ConfigSettingsDictionary[HoldOrders_ShowCreditColumnEnabled]
         = GetSetting(context, "PBS;Configuration;Hold Orders;Show Credit Column Enabled", 0);
        _ConfigSettingsDictionary[OrderEntry_SalesLineBreakdownEnabled]
         = GetSetting(context, "PBS;Configuration;Order Entry;SalesLine Breakdown Enabled", 0);
        _ConfigSettingsDictionary[OrderEntry_RequireBatchIDEnabled]
         = GetSetting(context, "PBS;Configuration;Order Entry;Require Batch ID Enabled", 0);
        _ConfigSettingsDictionary[OrderEntry_AutoGenerateSalesOrderNo]
         = GetSetting(context, "PBS;Configuration;Order Entry;Auto Generate Sales Order No", 1);
        _ConfigSettingsDictionary[InvoiceGeneration_FromBOLID_Enabled]
         = GetSetting(context, "PBS;Configuration;Invoice;GenerateFromBOL Enabled", 0);
        _ConfigSettingsDictionary[InvoiceGeneration_CreditInvoiceGenerator_Enabled]
         = GetSetting(context, "Invoice Generation;Credit Invoice Generator;Enabled", 0);
        _ConfigSettingsDictionary[CBS_Config_Auto_Acknowledge_Invoices]
        = GetSetting(context, "Invoice Generation;Auto-acknowledge Invoices (no accounts)", 0);

        //eCRM Integration 
        _ConfigSettingsDictionary[AllowRepTypeForEcrm]
           = GetSetting(context, "Integration;PBS;CTIBOD;AllowRepType", string.Empty);

        // Read config settings for CAD Integration
        _ConfigSettingsDictionary[CADIntegration_Enabled]
         = GetSetting(context, "PBS;CAD Integration Enable", 0);
        _ConfigSettingsDictionary[ESKO_AE_Enabled]
          = GetSetting(context, "PBS;ESKO Automation Engine Enable", 1);
        _ConfigSettingsDictionary[HotFolder_CADImage]
         = GetSetting(context, "PBS;Hot Folder", String.Empty);
        _ConfigSettingsDictionary[HotFolder_MISCADXJDF]
          = GetSetting(context, "PBS;Hot Folder;MISCADXJDF", String.Empty);
        _ConfigSettingsDictionary[HotFolder_MISCADZIP]
          = GetSetting(context, "PBS;Hot Folder;MISCADZIP", String.Empty);
        _ConfigSettingsDictionary[StockCountInventory_ItemIDFormator]
         = GetSetting(context, "PBS;Format Item ID for StockCountInventory", "{0}-{1}");
        _ConfigSettingsDictionary[StockCount_LostLocations]
         = GetSetting(context, "PBS;StockCount Lost Locations", string.Empty);
        _ConfigSettingsDictionary[StockCount_WriteOffLocations]
         = GetSetting(context, "PBS;StockCount WriteOff Locations", string.Empty);
        _ConfigSettingsDictionary[CustomerID_Field_IsAllowedToEdit]
         = GetSetting(context, "PBS;Allowed to Edit Customer CUST ID field", 0);//make default not to allowed for edit
        _ConfigSettingsDictionary[CBS_Config_DefaultSearchInCBSUIToLikeSearch]
         = GetSetting(context, "PBS;Default search in CBS UI to like search", 0); // Allow like search in CBS screens

        // ROGO Integration
        _ConfigSettingsDictionary[ROGO_LOGIN_URL] = GetSetting(context, "Integration;PBS;ROGO;Url", "http://localhost/pbs/login.jsp");

        // _ConfigSettingsDictionary[MultiPlant_PricingMode]
        //  = GetSetting(context, "PBS;QuickQuote;Multi Plant;Pricing Mode", (int)MultiPlantPricingModes.PricingOptionSimple);
        _ConfigSettingsDictionary[MultiPlant_ProductionPlant]
         = GetSetting(context, "PBS;QuickQuote;Multi Plant;Production Plant", 0);
        // _ConfigSettingsDictionary[MultiPlant_QuoteCosting]
        //  = GetSetting(context, "PBS;QuickQuote;Multi Plant;Quote Costing", (int)MultiPlantQuoteCostings.Lowest);

        _ConfigSettingsDictionary[Customer_MandatoryCustomerFieldsForQuality]
         = GetSetting(context, "PBS;Mandatory Customer Fields For Quality", 0); //make default = 0 = false

        _ConfigSettingsDictionary[MultiField_BoardGrade_Search_Enabled]
            = GetSetting(context, "PBS;Multi Field BoardGrade Search;Enabled", 0);
        // _ConfigSettingsDictionary[Default_ProductStyle_BuyOut]
        //     = GetSetting(context, "PBS;Product Creation;Default ProductStyleID For Buy Out", ProductStyle.DEFAULT_BUYOUT_PRODUCTSTYLEID);
        _ConfigSettingsDictionary[ShowGradeIdWithDescription]
            = GetSetting(context, "PBS;Configuration;Show GradeID With Description", 0);
        _ConfigSettingsDictionary[ShowSpecIdWithDeliverySpec]
            = GetSetting(context, "PBS;Configuration;Show SpecID With DeliverySpec", 0);


        // InterLink 

        _ConfigSettingsDictionary[Machine_Loading_Report_Days_To_Look_Forward]
            = GetSetting(context, "InterLink .NET;Machine Loading Report;Days To Look Forward", 28);

        _ConfigSettingsDictionary[Default_MaterialType_BuyOut]
            = GetSetting(context, "PBS;Material Creation;Default MaterialTypeID For Material To Buy", "Default BuyAsMaterial Type");
        #region RollStock
        _ConfigSettingsDictionary[RS_RollID_As_VendorRollID]
            = GetSetting(context, "Rollstock Web Service;Roll ID And Vendor Roll ID;Accept From Host;Enabled", false);
        _ConfigSettingsDictionary[RS_RollID_Prefix]
            = GetSetting(context, "Rollstock;On Creation;Roll ID;Prefix", "");
        _ConfigSettingsDictionary[RS_Supplier_RollID_Prefix]
            = GetSetting(context, "Rollstock;On Creation;Supplier Roll ID;Prefix", "");

        _ConfigSettingsDictionary[RS_Default_Diameter]
            = GetSetting(context, "Rollstock;Default Size Of Roll Diameter", 0.0);
        _ConfigSettingsDictionary[RS_Default_Core_Diameter]
            = GetSetting(context, "Rollstock;Default Size Of Roll Core", 0.0);
        _ConfigSettingsDictionary[RS_ASNRollReceipt_DisplayLineDueDate]
            = GetSetting(context, "Rollstock;ASN Roll Receipt;Display PO Line Due Date Enabled", false);

        _ConfigSettingsDictionary[RS_ASNRollReceipt_NewASNFlagEnabled]
            = GetSetting(context, "Rollstock;ASN Roll Receipt;New ASN Flag Enabled", false);

        _ConfigSettingsDictionary[RS_ASNRollReceipt_WaitForApprovalEnabled]
            = GetSetting(context, "Rollstock;ASN Roll Receipt;Wait For Approval Enabled", false);
        _ConfigSettingsDictionary[RS_ASNRollReceipt_WeightWarningPercent]
            = GetSetting(context, "Rollstock;ASN Roll Receipt;Weight Warning Percent", 100);
        _ConfigSettingsDictionary[RS_ASNRollReceipt_WeightBlockingPercent]
            = GetSetting(context, "Rollstock;ASN Roll Receipt;Weight Blocking Percent", 0);

        _ConfigSettingsDictionary[RS_ASNRollReceipt_ExternalPOLineKeyEnabled]
            = GetSetting(context, "CorrTrac User Interface;Purchase Orders;Show External PO Line Key;Enabled", false);
        #endregion
        _ConfigSettingsDictionary[Business_Spec_Cost_Report_Limit]
           = GetSetting(context, "PBS;Business Spec Cost Report Limit", 2000);

        _ConfigSettingsDictionary[Bottleneck_MachineLink]
            = GetSetting(context, "InterLink .NET;Machine Loading Report;Bottlneck Machine Link", 0);
        _ConfigSettingsDictionary[Backlog_SplitShiftOnDayBreak]
            = GetSetting(context, "InterLink .NET;Machine Loading Report;Split Shift On Day Break", 1);
        _ConfigSettingsDictionary[ShowGradeIdWithLegacyCode]
            = GetSetting(context, "PBS;Configuration;Show GradeID With Legacy Code", 0);
        _ConfigSettingsDictionary[PackingSpecificationFilePath]
            = GetSetting(context, "PBS;Default Packing Specification Files folder", "~/Content/images/CAD");
        _ConfigSettingsDictionary[NumberFormatToResetGenerator]
            = GetSetting(context, "PBS;Default Number format to reset Generator", "00001");
        _ConfigSettingsDictionary[PBSReportLogoPath]
        = GetSetting(context, "PBS;ReportLogoPath", AppDomain.CurrentDomain.BaseDirectory + "\\" + @"Content\images\ReportLogo\ePS_Pack_suitelogo.png");
        _ConfigSettingsDictionary[CBS_CommandTimeout_Settings_InSeconds]
           = GetSetting(context, "PBS;Configuration;Configure SqlCommand.CommandTimeout", 180);
        _ConfigSettingsDictionary[CBS_Allow_SecondaryPO_toUpdate_oneach_orderline]
           = GetSetting(context, "PBS;Configuration;Order Entry;Allow SecondaryPO to update on each order line", 0);
        _ConfigSettingsDictionary[CBS_Windows_ActiveDirectory]
          = GetSetting(context, "PBS;WindowsDomain;ActiveDirectory", "EFI");
        _ConfigSettingsDictionary[CBS_ConfigFG_LastTransactionRead]
         = GetSetting(context, "Integration;Plugin Loadtag Export;Last Transaction Read", 1);

        _ConfigSettingsDictionary[Unitizing_UnapproveValidEstimatesOnUnitizingUpdate]
            = GetSetting(context, "PBS;Delivery Spec Unitizing;Unapprove Valid Estimates On Unitizing Update", 0);
        _ConfigSettingsDictionary[AutomaticallyUpdateOrderDuedateOnReleaseHoldtoEarliestProducible]
            = GetSetting(context, "PBS;Ordering;Automatically update order due date on release hold to earliest producible", 0);
        _ConfigSettingsDictionary[CBS_ConfigFG_DefaultPlantLinkToShipToOnImportCustomer]
         = GetSetting(context, "PBS;Configuration;Default Plant Link To ShipToCustomer", 1);
        _ConfigSettingsDictionary[CBS_Config_AutoPopulateDueDate]
            = GetSetting(context, "PBS;Configuration;Auto Populate DueDate", 1);
        _ConfigSettingsDictionary[CostModel_Configure_BOD_CostModelGroupRuleName]
            = GetSetting(context, "PBS;Configuration;Set Cost Model Rule to show in BODs by Name", "");
        _ConfigSettingsDictionary[CBS_ConfigFG_DisableSinglePlantApproval]
            = GetSetting(context, "PBS;Configuration;Multi Plant: Disable Single Plant Approval", 0);
        _ConfigSettingsDictionary[CBS_ConfigFG_EnableSpecificationSendToESKOButton]
            = GetSetting(context, "PBS;Configuration;Enable Specification send to ESKO", 0);
        _ConfigSettingsDictionary[CBS_Config_DisableFlatPricing]
            = GetSetting(context, "PBS;Orders;PricingStrategy;Disable Flat Pricing", 1);
        _ConfigSettingsDictionary[CBS_Config_PreventOrderEntryWhenOrderedQuantityLessThanEstimateQuantity]
         = GetSetting(context, "PBS;Orders;Prevent Order Entry when Ordered Quantity less than estimated quantity", 1);

        // _ConfigSettingsDictionary[CBS_Config_PercentageOfCorrugatorWaste]
        //     = ReconcileHelper.ConvertToCurrentCultureDouble(GetSetting(context, "PBS;Configuration;Percentage of Estimated Corrugator Waste to Send to MES", "100"));
        // _ConfigSettingsDictionary[CBS_Config_PercentageOfConvertingWaste]
        //     = ReconcileHelper.ConvertToCurrentCultureDouble(GetSetting(context, "PBS;Configuration;Percentage of Estimated Converting Waste to Send to MES", "100"));

        _ConfigSettingsDictionary[OrderHoldReasonForERPHold]
            = GetSetting(context, "PBS;Order Hold Reason When ERP OnHold", 0);

        _ConfigSettingsDictionary[EnforceGlobalDefaultsCheck]
            = GetSetting(context, "PBS;Configuration;Enforce GlobalDefaults Check", 0);
        _ConfigSettingsDictionary[UseCustomerMergeModuleForBOD]
           = GetSetting(context, "PBS;Use Customer Merge Module For BOD", 1);
    }

    public static String GetNextCUSTIDUNIQ_GEN(CorrDataDbContext context)
    {
        return context.GetKey("CUSTIDUNIQ_GEN").ToString();
    }

    public static Object GetConfigSettingFromDictionary(CorrDataDbContext context, int settingID)
    {
        var dictionary = GetConfigSettingsDictionary(context);
        return dictionary[settingID];

    }

    public static Object GetSetting(CorrDataDbContext context, String item, Object defaultValue)
    {
        Object configValue = defaultValue;
        var value = (from entry in context.ConfigSettings
                     where entry.Item == item
                     select entry.Setting).FirstOrDefault();
        if (value == null)
        {
            configValue = defaultValue;
        }
        else
        {
            if (defaultValue is int)
            {
                int result;
                if (!int.TryParse(value, out result))
                {
                    throw new Exception("Failed to parse config setting.");
                }
                configValue = result;
            }
            else // Assume it is of type string.
            {
                configValue = value;
            }
        }
        return configValue;
    }
}