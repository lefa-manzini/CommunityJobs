namespace CommunityJobs.API.Models
{
    public class JobImage
    {
        public int JobImageId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? PublicId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreing key

        public int JobId { get; set; }

        // Navigation properties 
        public Job Job { get; set; } = null!;
    }
}
