namespace Client.API.Models;

public record LessonDto
{
    public string GroupName { get; set; } = string.Empty;
    public int? Subgroup { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? Teacher { get; set; }
    public string? Link { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}
