using JuniorFootball.Application.DTOs.Training;


namespace Shared.DTOs.Training
{
    public class WeeklyPlanResponseDto
    {
        public string DayName { get; set; } = string.Empty;
        public bool IsToday { get; set; }
        public List<TrainingSessionDto> Sessions { get; set; } = new();
    }
}
