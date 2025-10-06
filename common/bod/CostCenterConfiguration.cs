namespace EFI.COM.OAGIS.V4;
// public partial class FieldType {

// }

public partial class PropertyType {
    private bool activeIndicatorField;

    private FieldType[] fieldType;

    private GeneralKeyValuePairTypeEFI[] generalKeyVal;

    CostCenterConfigurationKeyValuePairTypeEFI[] costCenterConfigurationField;
        
    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool activeIndicator {
        get {
            return this.activeIndicatorField;
        }
        set {
            this.activeIndicatorField = value;
        }
    }

    /// <remarks/>
    /// <summary>
    /// Gets or sets the cost center configuration.
    /// </summary>
    /// <value>
    /// The cost center configuration.
    /// </value>
    [System.Xml.Serialization.XmlElementAttribute("CostCenterConfigurationKeyValuePair")]
    public CostCenterConfigurationKeyValuePairTypeEFI[] CostCenterConfiguration {
        get {
            return this.costCenterConfigurationField;
        }
        set {
            this.costCenterConfigurationField = value;
        }
    }
    [System.Xml.Serialization.XmlElementAttribute("Field")]
    public FieldType[] Field {
        get {
            return this.fieldType;
        }
        set {
            this.fieldType = value;
        }
    }

    [System.Xml.Serialization.XmlElementAttribute("GeneralKeyValuePair")]
    public GeneralKeyValuePairTypeEFI[] GeneralKeyValuePair {
        get {
            return this.generalKeyVal;
        }
        set {
            this.generalKeyVal = value;
        }
    }


}