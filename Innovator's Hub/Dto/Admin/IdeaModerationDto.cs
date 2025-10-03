using System;

namespace Innovator_s_Hub.DTOs.Admin
{
    public class IdeaModerationDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Tags { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal? Budget { get; set; }
        public string Status { get; set; } = "Pending";
        public int UserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
