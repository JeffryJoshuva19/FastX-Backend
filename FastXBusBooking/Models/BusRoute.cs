namespace FastXBusBooking.Models
{
    public class BusRoute
    {
        public int RouteId { get; set; }
        public int OriginId { get; set; }
        public LocationMaster Origin { get; set; }
        public int DestinationId { get; set; }
        public LocationMaster Destination { get; set; }
        public double DistanceKm { get; set; }
        public string EstimatedTime { get; set; }



    }
}
