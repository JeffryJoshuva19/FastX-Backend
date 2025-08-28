namespace FastXBusBooking.Models
{
    public class Seat
    {
        public int SeatId { get; set; }
        public int BusId { get; set; }
        public Bus Bus { get; set; }
        public string SeatNumber { get; set; }
        public bool IsSleeper { get; set; }
        public bool IsWindow { get; set; }



    }
}
