namespace FastXBusBooking.Models.DTOs
{
    public class BusRouteRequestDto
    {
        public int RouteId { get; set; }
        public int OriginId { get; set; }
        public int DestinationId { get; set; }
        public double DistanceKm { get; set; }
        public string EstimatedTime { get; set; }
    }
}
