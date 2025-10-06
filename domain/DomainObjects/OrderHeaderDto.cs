using corr.integration.common;
using Newtonsoft.Json;

namespace corr.integration.domain;

public class OrderHeaderDto : IPlantEntity
{
    [JsonProperty(Order = -7)]
    public virtual string? TransactionType { get; set; }

    [JsonProperty(Order = -6)]
    public virtual Int32? TRANSACTIONINDEX { get; set; }

    [JsonProperty("PLANTID", Order = -5)]
    public virtual string? PLANTID { get; set; }

    [JsonProperty("ORDERID", Order = -4)]
    public virtual string? ORDERID { get; set; }

    [JsonProperty("PARTID", Order = -3)]
    public virtual string? PARTID { get; set; }
}

