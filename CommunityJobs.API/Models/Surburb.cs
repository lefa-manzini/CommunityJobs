namespace CommunityJobs.API.Models
{
    public class Surburb
    {
        public int SurburbId { get; set; }
        public string SurbName { get; set; } = string.Empty;

        // Foreign key
        public int TownId { get; set; }

        // navigation properties
        public Town Town { get; set; } = null!;
    }
}
