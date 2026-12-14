namespace CommunityJobs.API.Models
{
    public class Province
    {
        public int ProvinceId { get; set; }
        public string ProvinceName { get; set; } = string.Empty;

        public ICollection<Town> Towns { get; set; } = new List<Town>();
    }
}
