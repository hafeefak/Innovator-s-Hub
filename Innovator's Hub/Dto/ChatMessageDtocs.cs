namespace Innovator_s_Hub.DTOs
{
    public class ChatMessageDto
    {
        public int ChatSessionId { get; set; }
        public int FromUserId { get; set; }
        public int ToUserId { get; set; }
        public string Content { get; set; }
    }
}
