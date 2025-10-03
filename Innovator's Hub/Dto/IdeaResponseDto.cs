namespace Innovator_s_Hub.DTOs
{
    public class IdeaResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string Status { get; set; }
        public decimal? Budget { get; set; }
        public string EntrepreneurName { get; set; }
    }
}
