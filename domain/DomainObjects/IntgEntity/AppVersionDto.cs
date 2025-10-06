namespace corr.integration.intg.entity;

public class AppVersionDto
{
    public int Id { get; set; }
    public string Module { get; set; }
    public string Version { get; set; }
    public int Major { get; set; }
    public int Minor { get; set; }
    public int Patch { get; set; }
    public bool Active { get; set; }
    public DateTime? CDate { get; set; }
}