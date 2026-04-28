using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs.Post
{
    public class CreatePostRequest
    {
        public string Content { get; set; } = string.Empty;
        public IFormFile? File { get; set; }
    }
}
