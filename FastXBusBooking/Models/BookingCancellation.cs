namespace FastXBusBooking.Models
{
    public class BookingCancellation
    {
        public int CancellationId { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; }
        public DateTime CancelledDate { get; set; }
        public double RefundAmount { get; set; }
        public string RefundStatus { get; set; }



    }
}
