namespace FastXBusBooking.Models
{
    public class Schedule
    {
        public int ScheduleId { get; set; }
        public int BusId { get; set; }
        public Bus Bus { get; set; }
        public int RouteId { get; set; }
        public BusRoute Route { get; set; }
        public DateTime DepartureDateTime { get; set; }
        public DateTime ArrivalDateTime { get; set; }
        public double Fare { get; set; }
        public int AvailableSeats { get; set; }


    }
}
