using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs.Training
{
    public class WeeklyActivityDto
    {
        public string DayName { get; set; } // "Mon", "Tue"...
        public int XpEarned { get; set; }
    }
}
