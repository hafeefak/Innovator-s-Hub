namespace Innovator_s_Hub.Models
{
    public class Like
    {
        public int Id { get; set; }
        public int IdeaId { get; set; }
        public int InvestorId { get; set; }

        public Idea Idea { get; set; }
        public User Investor { get; set; }
    }
}
