namespace FastXBusBooking.Models.DTOs
{
    public class SearchResponseDto
    {
        public int ScheduleId { get; set; }
        public string BusName { get; set; }
        public string BusType { get; set; }
        public DateTime DepartureDateTime { get; set; }
        public DateTime ArrivalDateTime { get; set; }
        public double Fare { get; set; }
        public int AvailableSeats { get; set; }
    }

}
