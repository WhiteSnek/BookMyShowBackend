namespace BookMyShowBackend.Models
{
    public class Tickets
    {
        public required string Id { get; set; }
        public required string BookingId { get; set; }
        public required string SeatId { get; set; }
        public required decimal Price { get; set; }
    }
}
