namespace FastXBusBooking.Models.DTOs
{
    public class SearchRequestDto
    {
        public string origin { get; set; }
        public string Destination { get; set; }
        public DateTime TravelDate { get; set; }

        //public string? BusType { get; set; } // Optional filter (AC, Non-AC, Sleeper)
        //public double? MinFare { get; set; } // Optional
        //public double? MaxFare { get; set; } // Optional
    }

}
