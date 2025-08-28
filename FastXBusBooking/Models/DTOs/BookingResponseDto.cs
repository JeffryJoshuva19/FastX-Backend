namespace FastXBusBooking.Models.DTOs
{
    public class BookingResponseDto
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public int ScheduleId { get; set; }
        public List<int> SeatIds { get; set; }
        public double TotalAmount { get; set; }
        public string BookingStatus { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime BookingDateTime { get; set; }
        public List<BookingDetailDto> BookingDetails { get; set; }
        public PaymentResponseDto Payment { get; set; }
        //public List<SeatDto> Seats { get; set; }
    }
}
