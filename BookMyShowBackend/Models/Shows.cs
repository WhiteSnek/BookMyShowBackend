namespace BookMyShowBackend.Models
{
    public class Shows
    {
        public required string Id { get; set; }
        public required string MovieId { get; set; }
        public required string ScreenId { get; set; }
        public required DateTime StartTime { get; set; }
        public required DateTime EndTime { get; set; }
        public required decimal Price { get; set; }
    }
}
