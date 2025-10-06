namespace corr.app.model;

public class SchemaChangeLog
{
    public int Id { get; set; }
    public string Tag { get; set; }
    public string Author { get; set; }
    public string SqlFile { get; set; }
    public string Version { get; set; }
    public string Status { get; set; }
    public string Error { get; set; }
    public DateTime CDate { get; set; }
}