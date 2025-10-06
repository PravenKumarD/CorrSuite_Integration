using corr.integration.exporthandler;
using Quartz;

namespace corr.integration.exportjob;

public class ScheduleJob : IJob
{
    private readonly IScheduleExporter _exporter;
    public ScheduleJob(IScheduleExporter exporter)
    {
        _exporter = exporter;
    }
    public async Task Execute(IJobExecutionContext context)
    {
        // await _exporter.ExportAsync();
    }
}