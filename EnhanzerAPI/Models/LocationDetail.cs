namespace EnhanzerAPI.Models
{
    public class LocationDetail
    {
        public int Id { get; set; }
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
