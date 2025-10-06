namespace corr.integration.metrics.counters;

public interface ICommonMetricService {
    void TestStatusMetric(int status);
    void ReportSuccessDispatch(string destination);
    void ReportDispatchFail(string destination);
    void ReportImportData(string message, bool status);
    void ReportExportData(string message, bool status);
    void ReportTimeTaken(string message, int time);
    void ReportExportError(string entity, string error);
    void EflowConnectionStatus(int status);
}