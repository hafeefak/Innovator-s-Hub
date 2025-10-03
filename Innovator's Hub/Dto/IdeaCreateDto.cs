namespace Innovator_s_Hub.DTOs
{
    public class IdeaCreateDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Tags { get; set; }
        public string Category { get; set; }
        public decimal? Budget { get; set; }
    }
}
