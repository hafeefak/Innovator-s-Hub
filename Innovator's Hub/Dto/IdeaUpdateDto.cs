namespace Innovator_s_Hub.DTOs
{
    // Use nullable properties so updates can be partial
    public class IdeaUpdateDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public decimal? Budget { get; set; }
        public string? Tags { get; set; }
        public string? Category { get; set; }
    }
}
