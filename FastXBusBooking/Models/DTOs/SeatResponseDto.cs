namespace FastXBusBooking.Models.DTOs
{
    public class SeatResponseDto
    {
        public int SeatId { get; set; }
        public int BusId { get; set; }
        public string SeatNumber { get; set; }
        public bool IsSleeper { get; set; }
        public bool IsWindow { get; set; }
    }
}
