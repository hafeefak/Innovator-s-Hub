using Innovator_s_Hub.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsBlocked { get; set; } = false;


    public ICollection<Idea> Ideas { get; set; } = new List<Idea>();
    public ICollection<Like> Likes { get; set; } = new List<Like>();
    public ICollection<Save> Saves { get; set; } = new List<Save>();
    public ICollection<ChatSession> InvestorChatSessions { get; set; }
    public ICollection<ChatSession> EntrepreneurChatSessions { get; set; }
    public ICollection<Message> SentMessages { get; set; } = new List<Message>();
    public ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();
}
