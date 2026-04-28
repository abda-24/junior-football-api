using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs.Drill
{
    public class CreateTrainingSessionRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int ExpectedDurationMinutes { get; set; }
        public int RewardXp { get; set; }
        public string ThumbnailUrl { get; set; }
        public List<CreateDrillRequest> Drills { get; set; }
    }
}
