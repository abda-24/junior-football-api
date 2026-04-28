using JuniorFootball.Domain.Common;
using JuniorFootball.Domain.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

public class UserWeeklyPlan : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public virtual ApplicationUser User { get; set; } = null!;

    public DayOfWeek Day { get; set; }

    public string TrainingSessionId { get; set; } = string.Empty;

    [ForeignKey(nameof(TrainingSessionId))]
    public virtual TrainingSession TrainingSession { get; set; } = null!;

    public bool IsCompleted { get; set; } = false;
}