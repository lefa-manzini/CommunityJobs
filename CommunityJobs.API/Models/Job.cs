namespace CommunityJobs.API.Models
{
    public class Job
    {
        public int JobId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string JobDescription { get; set; } = string.Empty;
        public decimal PaymentAmount { get; set; }
        public string PaymentType { get; set; } = string.Empty;
        public DateTime? WorkDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string Status {  get; set; } = "Active";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }

        // Foreign Keys
        public string UserId { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public int TownId { get; set; }
        public int? SurburbId { get; set; }

        // Navigation Properties
        public ApplicationUser User { get; set; } = null!;
        public Category Category { get; set; } = null!;
        public Town Town { get; set; } = null!;
        public Surburb? Surburb { get; set; } = null!;

        public ICollection<JobImage> JobImages { get; set; } = new List<JobImage>();
        public ICollection<SavedJob> SavedJobs { get; set; } = new List<SavedJob>();



    }
}
