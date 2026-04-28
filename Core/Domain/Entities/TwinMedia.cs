using System;
using JuniorFootball.Domain.Common;

namespace JuniorFootball.Domain.Entities;

public class TwinMedia : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty; // المسار اللوكال للفيديو
    public string MediaType { get; set; } = string.Empty;

    public Guid TwinPlayerId { get; set; }
    public virtual TwinPlayer TwinPlayer { get; set; } = null!;
}