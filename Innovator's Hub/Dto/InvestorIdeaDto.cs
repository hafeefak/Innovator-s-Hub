namespace InnovatorsHub.Dto
{
    public class InvestorIdeaDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Tags { get; set; }
        public string Category { get; set; }
        public decimal? Budget { get; set; }
        public string InnovatorName { get; set; }
        public bool IsLiked { get; set; }
        public bool IsSaved { get; set; }
    }
}
