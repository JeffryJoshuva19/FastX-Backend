using FastXBusBooking.Services;

namespace FastXBusBooking.Models.DTOs
{
    public class BookingDetailDto
    {
        //public SeatService seats { get; set; }
        public int SeatId { get; set; }
        public double Price { get; set; }
        public string SeatNumber { get; set; }
        public string PassengerType { get; set; }
        // public List<string> Seats { get; set; }
    }
}
