using System;

namespace Innovator_s_Hub.Models
{
    public class Message
    {
        public int Id { get; set; }
        public int ChatSessionId { get; set; }
        public int FromUserId { get; set; }
        public int ToUserId { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public ChatSession ChatSession { get; set; }
        public User FromUser { get; set; }
        public User ToUser { get; set; }
    }
}
