using System.Diagnostics.Metrics;
using Microsoft.AspNetCore.Mvc;
using Prometheus;

namespace corr.integration.metrics.counters;

public class CommonMetricService : ICommonMetricService
{
    private readonly Counter<int> _successfulHealthCounter;
    private readonly Counter<int> _dispatchSuccessCounter;
    private readonly Counter<int> _dispatchFailCounter;
    private readonly Counter<int> _importDataCounter;
    private readonly Counter<int> _exportDataCounter;
    private readonly Histogram<int> _exportTimeCounter;
    private readonly Counter _exportErrorCounter;
    private readonly Gauge _eFlowConnectionStatus;
    public CommonMetricService(IMeterFactory meterFactory)
    {
        var meter = meterFactory.Create("CustomMetrics");
        _successfulHealthCounter = meter.CreateCounter<int>("health_check_successful_counter");
        _dispatchSuccessCounter = meter.CreateCounter<int>("dispatch_success_counter");
        _dispatchFailCounter = meter.CreateCounter<int>("dispatch_fail_counter");
        _importDataCounter = meter.CreateCounter<int>("import_data_counter");
        _exportDataCounter = meter.CreateCounter<int>("export_data_counter");
        _exportTimeCounter = meter.CreateHistogram<int>("export_time_record");
        _eFlowConnectionStatus = Metrics.CreateGauge("eflow_connection_status_guage", "Indicates whether system is connected to eFlow or not");
        // _exportTimeCounter = meter.CreateObservableGauge<int>("export_time_taken");

        _exportErrorCounter = Metrics.CreateCounter(
            "export_errors_total",
            "Total number of export errors occurred",
            new CounterConfiguration
            {
                LabelNames = new[] { "error_type", "entity" }
            });
    }

    public void ReportSuccessDispatch(string destination)
    {
        Console.WriteLine("Setting status to: " + destination);
        _dispatchSuccessCounter.Add(1,
            new KeyValuePair<string, object?>("dispatch_status", destination));
    }

    public void ReportDispatchFail(string destination)
    {
        Console.WriteLine("Setting status to: " + destination);
        _dispatchFailCounter.Add(1,
            new KeyValuePair<string, object?>("dispatch_fail", destination));
    }

    public void TestStatusMetric(int status) {
        Console.WriteLine("Setting status to: " + status);
         _successfulHealthCounter.Add(1,
            new KeyValuePair<string, object?>("health_check_success", "health_check"));
    }

    public void ReportImportData(string message, bool status) {
        Console.WriteLine("Setting status to: " + message);
        _importDataCounter.Add(1,
            new KeyValuePair<string, object?>(message, status));
    }
    public void ReportExportData(string message, bool status) {
        Console.WriteLine("Setting status to for export: " + message);
        _exportDataCounter.Add(1,
            new KeyValuePair<string, object?>(message, status));
    }

    public void ReportTimeTaken(string message, int time) {
        Console.WriteLine("Setting status to for export: " + message);
        _exportTimeCounter.Record(time, new KeyValuePair<string, object?>("message", message));   
    }

    public void ReportExportError(string entity, string error)
    {
        _exportErrorCounter.WithLabels([error, entity]).Inc();
    }

    public void EflowConnectionStatus(int status)
    {
        _eFlowConnectionStatus.Set(status);
    }
}