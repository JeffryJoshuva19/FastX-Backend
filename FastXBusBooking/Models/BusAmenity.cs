namespace FastXBusBooking.Models
{
    public class BusAmenity
    {
        public int BusAmenityId { get; set; }
        public int BusId { get; set; }
        public Bus Bus { get; set; }
        public int AmenityId { get; set; }
        public AmenityMaster Amenity { get; set; }



    }
}
