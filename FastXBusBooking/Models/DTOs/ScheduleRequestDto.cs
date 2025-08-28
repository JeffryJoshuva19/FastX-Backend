namespace FastXBusBooking.Models.DTOs
{
    public class ScheduleRequestDto
    {
        public int BusId { get; set; }
        public int RouteId { get; set; }
        public DateTime DepartureDateTime { get; set; }
        public DateTime ArrivalDateTime { get; set; }
        public double Fare { get; set; }
        public int AvailableSeats { get; set; }
    }

}
