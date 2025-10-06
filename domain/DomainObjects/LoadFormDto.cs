using Newtonsoft.Json;

namespace corr.integration.domain
{
    public class LoadFormDto : OrderHeaderDto
    {
        [JsonProperty("ITEMSPERLOAD")]
        public int? ITEMSPERLOAD { get; set; }

        [JsonProperty("SHEETSPERLOAD")]
        public int? SHEETSPERLOAD { get; set; }

        [JsonProperty("STACKINGPATTERN")]
        public string? STACKINGPATTERN { get; set; }

        [JsonProperty("STRAPPATTERN")]
        public string? STRAPPATTERN { get; set; }

        [JsonProperty("COMPRESSION")]
        public int? COMPRESSION { get; set; }

        [JsonProperty("PROTECTIONCODE")]
        public string? PROTECTIONCODE { get; set; }

        [JsonProperty("LOADLENGTH")]
        public double? LOADLENGTH { get; set; }

        [JsonProperty("LOADWIDTH")]
        public double? LOADWIDTH { get; set; }

        [JsonProperty("LOADHEIGHT")]
        public double? LOADHEIGHT { get; set; }

        [JsonProperty("BUNDLEHEIGHT")]
        public double? BUNDLEHEIGHT { get; set; }

        [JsonProperty("LINEPREFERENCE")]
        public string? LINEPREFERENCE { get; set; }

        [JsonProperty("PALLETTYPE")]
        public string? PALLETTYPE { get; set; }

        [JsonProperty("PALLETIZINGCODE")]
        public string? PALLETIZINGCODE { get; set; }

        [JsonProperty("ITEMSPERBUNDLE")]
        public int? ITEMSPERBUNDLE { get; set; }

        [JsonProperty("BUNDLESPERTIER")]
        public int? BUNDLESPERTIER { get; set; }

        [JsonProperty("TIERSPERUNIT")]
        public int? TIERSPERUNIT { get; set; }

        [JsonProperty("WRAPPINGCODE")]
        public string? WRAPPINGCODE { get; set; }

        [JsonProperty("BUNDLESTRAPCODE")]
        public string? BUNDLESTRAPCODE { get; set; }

        [JsonProperty("TAGFORMAT")]
        public int? TAGFORMAT { get; set; }

        [JsonProperty("TAGSPERUNIT")]
        public int? TAGSPERUNIT { get; set; }

        [JsonProperty("CONVEYORINFO")]
        public string? CONVEYORINFO { get; set; }

        [JsonProperty("STACKINGCODE")]
        public string? STACKINGCODE { get; set; }

        [JsonProperty("COMPRESSIONCODE")]
        public string? COMPRESSIONCODE { get; set; }

        [JsonProperty("STRAPPINGCODE")]
        public string? STRAPPINGCODE { get; set; }

        [JsonProperty("TOTALLOADWEIGHT")]
        public double? TOTALLOADWEIGHT { get; set; }

        [JsonProperty("SPECIALINSTR")]
        public string? SPECIALINSTR { get; set; }

        [JsonProperty("PROTECTIONCODE2")]
        public string? PROTECTIONCODE2 { get; set; }

        [JsonProperty("PALLETQUANTITY")]
        public int? PALLETQUANTITY { get; set; }

        [JsonProperty("CAPTYPE")]
        public string? CAPTYPE { get; set; }

        [JsonProperty("CAPQUANTITY")]
        public int? CAPQUANTITY { get; set; }

        [JsonProperty("PALLETWIDTH")]
        public double? PALLETWIDTH { get; set; }

        [JsonProperty("PALLETLENGTH")]
        public double? PALLETLENGTH { get; set; }

        [JsonProperty("PALLETSINLENGTH")]
        public int? PALLETSINLENGTH { get; set; }

        [JsonProperty("PALLETSINWIDTH")]
        public int? PALLETSINWIDTH { get; set; }

        [JsonProperty("PALLETROTATE")]
        public int? PALLETROTATE { get; set; }

        [JsonProperty("STACKINGPROHIBITED")]
        public int? STACKINGPROHIBITED { get; set; }

        [JsonProperty("LOADINSTRUCTIONS")]
        public string? LOADINSTRUCTIONS { get; set; }
    }
}
