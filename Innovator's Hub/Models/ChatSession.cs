using System;
using System.Collections.Generic;

namespace Innovator_s_Hub.Models
{
    public class ChatSession
    {
        public int Id { get; set; }
        public int IdeaId { get; set; }
        public int InvestorId { get; set; }
        public int EntrepreneurId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Idea Idea { get; set; }
        public User Investor { get; set; }
        public User Entrepreneur { get; set; }
        public ICollection<Message> Messages { get; set; }
    }
}
