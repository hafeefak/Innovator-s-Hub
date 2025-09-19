using System;
using System.Collections.Generic;

namespace Innovator_s_Hub.Models
{
    public class Idea
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Tags { get; set; }
        public string Category { get; set; }
        public decimal? Budget { get; set; }
        public int UserId { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User User { get; set; }
        public ICollection<Like> Likes { get; set; }
        public ICollection<Save> Saves { get; set; }
    }
}
