namespace BookMyShowBackend.Models
{
    public class Seats
    {
        public required string Id {  get; set; }
        public required string ScreenId { get; set; }
        public required string Row {  get; set; }
        public required int Number {  get; set; }
        public required string SeatType {  get; set; }
    }
}
