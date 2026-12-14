namespace CommunityJobs.API.Models
{
    public class Town
    {
        public int TownId { get; set; }
        public string TownName { get; set; } = string.Empty;

        // Foreign key
        public int ProvinceId { get; set; }

        // Navigation properties
        public Province Province { get; set; } = null!;

        public ICollection<Surburb> Surburbs { get; set; } = new List<Surburb>();
    }
}
