namespace CommunityJobs.API.Models
{
    public class SavedJob
    {
        public int SavedJobId { get; set; }
        public DateTime SavedAt { get; set; } = DateTime.UtcNow;

        // Foreign Keys
        public string UserId { get; set; } = string.Empty;
        public int JobId { get; set; }

        // Navigation Properties
        public ApplicationUser User { get; set; } = null!;
        public Job Job { get; set; } = null!;
        
    }
}
