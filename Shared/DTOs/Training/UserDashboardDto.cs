using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs.Training
{
    public class UserDashboardDto
    {
        public int TotalXp { get; set; }
        public int TotalSessionsCount { get; set; }
        public List<WeeklyActivityDto> WeeklyProgress { get; set; }
    }
}
