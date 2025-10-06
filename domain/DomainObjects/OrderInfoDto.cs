using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class OrderInfoDto : InternalSpecDto
    {
        [JsonProperty("CUSTOMERNAME")]
        public string? CUSTOMERNAME { get; set; }

        [JsonProperty("CUSTOMERID")]
        public string? CUSTOMERID { get; set; }

        [JsonProperty("CUSTOMERPO")]
        public string? CUSTOMERPO { get; set; }

        [JsonProperty("CUSTOMERITEMID")]
        public string? CUSTOMERITEMID { get; set; }

        [JsonProperty("SALESCODE")]
        public string? SALESCODE { get; set; }

        [JsonProperty("SHIPMENTID")]
        public string? SHIPMENTID { get; set; }

        [JsonProperty("SHIPTOCUSTNAME")]
        public string? SHIPTOCUSTNAME { get; set; }

        [JsonProperty("SHIPTOCITY")]
        public string? SHIPTOCITY { get; set; }

        [JsonProperty("SHIPTOSTATE")]
        public string? SHIPTOSTATE { get; set; }

        [JsonProperty("SHIPPINGZONE")]
        public string? SHIPPINGZONE { get; set; }

        [JsonProperty("WAREHOUSEFLAG")]
        public int? WAREHOUSEFLAG { get; set; }

        [JsonProperty("DUEDATE")]
        public DateTime? DUEDATE { get; set; }

        [JsonProperty("DUETIME")]
        public string? DUETIME { get; set; }

        [JsonProperty("ORDEREDDATE")]
        public DateTime? ORDEREDDATE { get; set; }

        [JsonProperty("ORDEREDTIME")]
        public string? ORDEREDTIME { get; set; }

        [JsonProperty("EARLYSTARTDATE")]
        public DateTime? EARLYSTARTDATE { get; set; }

        [JsonProperty("EARLYSTARTTIME")]
        public string? EARLYSTARTTIME { get; set; }

        [JsonProperty("LASTCOMPLETETIME")]
        public string? LASTCOMPLETETIME { get; set; }

        [JsonProperty("ITEMSORDERED")]
        public int? ITEMSORDERED { get; set; }

        [JsonProperty("ITEMSTOMFG")]
        public int? ITEMSTOMFG { get; set; }

        [JsonProperty("MINMFGQTY")]
        public int? MINMFGQTY { get; set; }

        [JsonProperty("ITEMSTOINVENTORY")]
        public int? ITEMSTOINVENTORY { get; set; }

        [JsonProperty("ITEMSTOSHIP")]
        public int? ITEMSTOSHIP { get; set; }

        [JsonProperty("BLANKSREQUIRED")]
        public int? BLANKSREQUIRED { get; set; }

        [JsonProperty("BLANKSTOCORR")]
        public int? BLANKSTOCORR { get; set; }

        [JsonProperty("BLANKSFROMINVENT")]
        public int? BLANKSFROMINVENT { get; set; }

        [JsonProperty("BLANKSTOFINISH")]
        public int? BLANKSTOFINISH { get; set; }

        [JsonProperty("BLANKSTOINVENT")]
        public int? BLANKSTOINVENT { get; set; }

        [JsonProperty("SPECIALINSTR")]
        public string? SPECIALINSTR { get; set; }

        [JsonProperty("DUEDATECODE")]
        public string? DUEDATECODE { get; set; }

        [JsonProperty("LATECOMPLETETIME")]
        public string? LATECOMPLETETIME { get; set; }

        [JsonProperty("CORRUGATEDTIME")]
        public string? CORRUGATEDTIME { get; set; }

        [JsonProperty("CORRUGATEDDATE")]
        public DateTime? CORRUGATEDDATE { get; set; }

        [JsonProperty("CUSTOMERPRIORITY")]
        public int? CUSTOMERPRIORITY { get; set; }

        [JsonProperty("HOLDREASONCODE")]
        public string? HOLDREASONCODE { get; set; }

        [JsonProperty("LATECOMPLETEDATE")]
        public DateTime? LATECOMPLETEDATE { get; set; }

        [JsonProperty("ORDERPRIORITY")]
        public int? ORDERPRIORITY { get; set; }

        [JsonProperty("PROMISEDROUTING")]
        public int? PROMISEDROUTING { get; set; }

        [JsonProperty("TRACKINGSTATUS")]
        public int? TRACKINGSTATUS { get; set; }

        [JsonProperty("ORDERTYPE")]
        public int? ORDERTYPE { get; set; }

        [JsonProperty("SALESORDERNO")]
        public string? SALESORDERNO { get; set; }

        [JsonProperty("SALESORDERPOSITIONNO")]
        public int? SALESORDERPOSITIONNO { get; set; }

        [JsonProperty("MISCINFO")]
        public string? MISCINFO { get; set; }

        [JsonProperty("PRODUCTDESCRIPTION")]
        public string? PRODUCTDESCRIPTION { get; set; }

        [JsonProperty("CUSTOMERPO2")]
        public string? CUSTOMERPO2 { get; set; }

        [JsonProperty("SHIPTOADDRESS1")]
        public string? SHIPTOADDRESS1 { get; set; }

        [JsonProperty("SHIPTOADDRESS2")]
        public string? SHIPTOADDRESS2 { get; set; }

        [JsonProperty("CUSTOMERORDERID")]
        public string? CUSTOMERORDERID { get; set; }

        [JsonProperty("MAX_OVERRUN")]
        public int? MAX_OVERRUN { get; set; }

        [JsonProperty("AUXINSTRUCTIONS")]
        public string? AUXINSTRUCTIONS { get; set; }

        [JsonProperty("CUSTOMERPICKUP")]
        public int? CUSTOMERPICKUP { get; set; }

        [JsonProperty("SHIPTOZIP")]
        public string? SHIPTOZIP { get; set; }

        [JsonProperty("SHIPTOCODE")]
        public string? SHIPTOCODE { get; set; }

        [JsonProperty("SHIPTOCOUNTRY")]
        public string? SHIPTOCOUNTRY { get; set; }

        [JsonProperty("SHIPTOCUSTID")]
        public string? SHIPTOCUSTID { get; set; }

        [JsonProperty("SHIPPINGINSTRUCTIONS")]
        public string? SHIPPINGINSTRUCTIONS { get; set; }

        [JsonProperty("REQUESTEDDUEDATE")]
        public DateTime? REQUESTEDDUEDATE { get; set; }

        [JsonProperty("INPUTWIPID")]
        public string? INPUTWIPID { get; set; }

        [JsonProperty("LOTID")]
        public string? LOTID { get; set; }

        [JsonProperty("SHIPFROMWAREHOUSE")]
        public string? SHIPFROMWAREHOUSE { get; set; }

        [JsonProperty("MINSHIPUNDER")]
        public int? MINSHIPUNDER { get; set; }

        [JsonProperty("MAXSHIPOVER")]
        public int? MAXSHIPOVER { get; set; }

        [JsonProperty("SHIPDATETIME")]
        public DateTime? SHIPDATETIME { get; set; }

        [JsonProperty("EXTERNALOPERATIONS")]
        public string? EXTERNALOPERATIONS { get; set; }

        [JsonProperty("CSREPNAME")]
        public string? CSREPNAME { get; set; }

    }
}
