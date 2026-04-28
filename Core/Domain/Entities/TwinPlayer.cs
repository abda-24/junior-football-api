using System.Collections.Generic;
using JuniorFootball.Domain.Common;

namespace JuniorFootball.Domain.Entities;

public class TwinPlayer : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public string Description { get; set; } = string.Empty;

    public virtual ICollection<TwinMedia> MediaGallery { get; set; } = new List<TwinMedia>();
}