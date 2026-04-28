namespace JuniorFootball.Application.DTOs.Training;

public class DrillDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Repetitions { get; set; }
    public string? VideoUrl { get; set; }
    public int OrderIndex { get; set; }
}