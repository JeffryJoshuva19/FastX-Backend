namespace FastXBusBooking.Models.DTOs
{
    public class BookingRequestDto
    {
        public int ScheduleId { get; set; }
        public List<int> SeatIds { get; set; }
        public int PaymentMethodId { get; set; }
    }
}
