namespace corr.integration.importhandler;

public interface IEFlowHandler {
    Boolean InitializeService(IServiceScopeFactory serviceScopeFactory);
    void CheckAndReConnect();
    Boolean AnyErrors();
    Boolean DisconnectAll();
    void SetUri(Uri uri);
}