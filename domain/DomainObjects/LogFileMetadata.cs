using System.Diagnostics.Eventing.Reader;

namespace corr.integration.domain;

public class LogFileMetadata
{
    public string FileName { get; set; }
    public long Size { get; set; }
    public DateTime LastModified { get; set; }
    public long TimeDiffDelta { get; set; }
}