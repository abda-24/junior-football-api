using JuniorFootball.Domain.Common;

namespace JuniorFootball.Domain.Entities;

public class InjuryPrediction : BaseEntity
{
    public string Title { get; set; } = string.Empty; 
    public string Advice { get; set; } = string.Empty; 
}