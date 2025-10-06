using System.Xml.Serialization;
using corr.integration.domain;
using EFI.COM.OAGIS.V4;

public class BodMessageHelper {
    public static string GetCostCenterMessage(BodMessage<MachineDto> bodMessage) {
        ProcessFieldType processField = new ProcessFieldType();
        processField.ApplicationArea = new ApplicationAreaType();
        processField.ApplicationArea.Sender = new SenderType();
        processField.ApplicationArea.Sender.ConfirmationCodes = new ConfirmationCodesType();
        processField.ApplicationArea.Sender.ConfirmationCodes.ConfirmationCode = new ConfirmationCodeType();
        processField.ApplicationArea.Sender.ConfirmationCodes.ConfirmationCode.Value = "Always";

        processField.ApplicationArea.Sender.ID = [ new OpenIDType() ];
        processField.ApplicationArea.Sender.ID[0].schemeAgencyID = bodMessage.SenderId;
        processField.ApplicationArea.Sender.ID[0].Value = bodMessage.Facility;

        processField.ApplicationArea.CreationDateTime = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
        processField.ApplicationArea.BODID = new IDType();
        processField.ApplicationArea.BODID.Value = bodMessage.BodId;

        processField.DataArea = new ProcessFieldDataAreaType();
        processField.DataArea.Process = new ProcessType();
        processField.DataArea.Process.acknowledgeCode = "Always";
    
        
        processField.DataArea.Field = [ new FieldType() ];
        processField.DataArea.Field[0].actionCode = "UpSert";
        processField.DataArea.Field[0].FieldValue = [ new PropertyType() ];
        processField.DataArea.Field[0].FieldValue[0].actionCode = "UpSert";
        processField.DataArea.Field[0].FieldValue[0].activeIndicator = true;
        processField.DataArea.Field[0].FieldValue[0].CostCenterConfiguration = GetCostCenterFieldValues(bodMessage);
        
        processField.DataArea.Field[0].FieldValue[0].Field = [ new FieldType() ];
        
        processField.DataArea.Field[0].FieldValue[0].Field[0].actionCode = "UpSert";
        processField.DataArea.Field[0].FieldValue[0].Field[0].FieldValue = [ new PropertyType() ];
        processField.DataArea.Field[0].FieldValue[0].Field[0].FieldValue[0].actionCode = "UpSert";
        processField.DataArea.Field[0].FieldValue[0].Field[0].FieldValue[0].activeIndicator = true;
        processField.DataArea.Field[0].FieldValue[0].Field[0].FieldValue[0].CostCenterConfiguration = GetCostCenterFieldValues2(bodMessage);

        var temp = AddGenericValues(bodMessage);
        processField.DataArea.Field[0].FieldValue[0].Field[0].FieldValue[0].GeneralKeyValuePair = temp;
        
        processField.DataArea.Field[0].FieldValue[0].Field[0].FieldValue[0].Description = [ new DescriptionType() ];
        processField.DataArea.Field[0].FieldValue[0].Field[0].FieldValue[0].Description[0].Value = "Default";
        processField.DataArea.Field[0].FieldValue[0].Field[0].FieldValue[0].Key = new TextType();
        processField.DataArea.Field[0].FieldValue[0].Field[0].FieldValue[0].Key.Value = "CostCenterConfiguration";


        // XML serialize processField
        XmlSerializer serializer = new XmlSerializer(typeof(ProcessFieldType));
        using (StringWriter writer = new StringWriter())
        {
            serializer.Serialize(writer, processField);
            string xmlOutput = writer.ToString();
            
            // Optionally, you can print or use the xmlOutput string
            Console.WriteLine(xmlOutput);
            return xmlOutput;
        }
    }

    private static GeneralKeyValuePairTypeEFI[] AddGenericValues(BodMessage<MachineDto> bodMessage) {
        List<GeneralKeyValuePairTypeEFI> genValue = new List<GeneralKeyValuePairTypeEFI>();
        AddGenericValue(genValue, GeneralKeyEnumerationTypeEFI.DefaultBasisWeight, "0.125");
        AddGenericValue(genValue, GeneralKeyEnumerationTypeEFI.DefaultProductionWidth, "1000");
        AddGenericValue(genValue, GeneralKeyEnumerationTypeEFI.CostCenterType, bodMessage.Data.StationClass.ToString());

        AddGenericValue(genValue, GeneralKeyEnumerationTypeEFI.CostCenterClass, "1");
        AddGenericValue(genValue, GeneralKeyEnumerationTypeEFI.IPAddress, "1.0.0.127");
        AddGenericValue(genValue, GeneralKeyEnumerationTypeEFI.MetricIndicator, "True");
        AddGenericValue(genValue, GeneralKeyEnumerationTypeEFI.RelativeEfficiency, "1");

        return genValue.ToArray();
    }

    private static void AddGenericValue(List<GeneralKeyValuePairTypeEFI> fieldValue, GeneralKeyEnumerationTypeEFI key, string value) {
        fieldValue.Add(new GeneralKeyValuePairTypeEFI() {
            Key = key,
            Value = value
        });
    }
    private static CostCenterConfigurationKeyValuePairTypeEFI[] GetCostCenterFieldValues(BodMessage<MachineDto> bodMessage)
    {
        List<CostCenterConfigurationKeyValuePairTypeEFI> fieldValue = new List<CostCenterConfigurationKeyValuePairTypeEFI>();
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.MaxSpeed, bodMessage.Data.MaxKicks.ToString());
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.MaxWebs, "0");
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.MaxDeliveries, "0");
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.UsesMakeReady2Indicator, "True");
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.AutoCountType, "12");

        return fieldValue.ToArray();
    }

    private static CostCenterConfigurationKeyValuePairTypeEFI[] GetCostCenterFieldValues2(BodMessage<MachineDto> bodMessage)
    {
        List<CostCenterConfigurationKeyValuePairTypeEFI> fieldValue = new List<CostCenterConfigurationKeyValuePairTypeEFI>();
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.MaxWebs, "2");
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.MaxDeliveries, "4");
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.NearDoneUnit, "0");
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.NearDoneThreshold, "1");
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.StopSeconds, "2");
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.ObjectiveWastePercentage, "3.1");
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.ObjectiveRate, bodMessage.Data.AverageRunningSpeed.ToString());
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.ObjectiveMakeReadySeconds, bodMessage.Data.SetupAdjustment.ToString());
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.ScaleFactor, "1");
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.CylinderCircumference, "2400");
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.SavingThreshold, "");
        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.MakeReady2OverThreshold, "");

        AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.MachineStartSpeed, "");
        // AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.DefaultBasisWeight, "0.125");
        // AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.DefaultProductionWidth, "1000");
        // AddToConfiguration(fieldValue, CostCenterConfigurationEnumerationTypeEFI.MachineStartSpeed, "");
        return fieldValue.ToArray();
    }

    private static void AddToConfiguration(List<CostCenterConfigurationKeyValuePairTypeEFI> fieldValue, CostCenterConfigurationEnumerationTypeEFI key, string value) {
        fieldValue.Add(new CostCenterConfigurationKeyValuePairTypeEFI() {
            Key = key, 
            Value = value
        });
    }
}