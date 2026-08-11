namespace BookMyShowBackend.Models
{
    public class Bookings
    {
        public required string Id { get; set; }
        public required string UserId {  get; set; }
        public required string ShowId { get; set; }
        public required DateTime BookingTime {  get; set; }
        public StatusType Status { get; set; } = StatusType.Pending;
        public required decimal TotalAmount { get; set; }

    }

    public enum StatusType
    {
        Pending = 1,
        Confirmed = 2,
        Cancelled = 3
    }
}
