using System.ComponentModel.DataAnnotations.Schema;

namespace FastXBusBooking.Models
{
    public class BookingDetail
    {
        public int BookingDetailId { get; set; }
        public int BookingId { get; set; }
        //[ForeignKey("BookingId")]
        public Booking Booking { get; set; }
        public int SeatId { get; set; }
        //public List<string> Seat { get; set; }
        public double Price { get; set; }
        public string PassengerType { get; set; }
        public Seat Seat { get; set; }


    }
}
