namespace FastXBusBooking.Models.DTOs
{
    public class SeatRequestDto
    {
        public int BusId { get; set; }
        public string SeatNumber { get; set; }
        public bool IsSleeper { get; set; }
        public bool IsWindow { get; set; }
    }
}
