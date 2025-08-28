namespace FastXBusBooking.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public int ScheduleId { get; set; }
        public Schedule Schedule { get; set; }
        public DateTime BookingDate { get; set; }
        public double TotalAmount { get; set; }
        public int BookingStatusId { get; set; }
        public BookingStatusMaster BookingStatus { get; set; }
        public int PaymentStatusId { get; set; }
        public PaymentStatusMaster PaymentStatus { get; set; }
        public int PaymentMethodId { get; set; }
        public PaymentMethodMaster PaymentMethod { get; set; }
        public Payment Payment { get; set; }
        public ICollection<BookingDetail> BookingDetails { get; set; }

    }
}
