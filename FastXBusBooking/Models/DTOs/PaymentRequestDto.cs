namespace FastXBusBooking.Models.DTOs
{
    public class PaymentRequestDto
    {
        public int BookingId { get; set; }
        public double Amount { get; set; }
        public string TransactionId { get; set; }
        public int PaymentMethodId { get; set; }
    }
}
