using EFI.COM.OAGIS.V4;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace corr.integration.common;

public class BODResponse<TResponse> {
    
    public BODResponse(TResponse data, BusinessObjectDocumentTypeEFI pBaseBODObj)
    {
        Data = data;
        BODResponseModel = pBaseBODObj;
    }
    public BODResponse(TResponse data)
    {
        Data = data;
        BODResponseModel = null;
    }   
    public BODResponse(BusinessObjectDocumentTypeEFI pBaseBODObj)
    {
        BODResponseModel = pBaseBODObj;
    }
    public TResponse Data { get; set; }
    public BusinessObjectDocumentTypeEFI BODResponseModel { get; set; }
}