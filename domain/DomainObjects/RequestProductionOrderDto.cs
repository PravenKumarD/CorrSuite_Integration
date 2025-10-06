using corr.integration.common;
using Newtonsoft.Json;

namespace corr.integration.domain;

public class RequestProductionOrderDto: IPlantEntity {
   
    [JsonProperty("OrderID")]
    public string OrderID { get; set; }  
}