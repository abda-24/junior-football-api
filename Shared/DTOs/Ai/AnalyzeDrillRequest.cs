using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs.Ai
{
    public class AnalyzeDrillRequest
    {
        public string VideoUrl { get; set; } = string.Empty;
        public string DrillType { get; set; } = string.Empty;
    }
}
