namespace FastXBusBooking.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; }
        public string TransactionId { get; set; }
        public double Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public int PaymentMethodId { get; set; }
        public PaymentMethodMaster PaymentMethod { get; set; }
        public int PaymentStatusId { get; set; }
        public PaymentStatusMaster PaymentStatus { get; set; }


    }
}
