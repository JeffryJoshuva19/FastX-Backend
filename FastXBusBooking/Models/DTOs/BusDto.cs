namespace FastXBusBooking.Models.DTOs
{
    public class BusDto
    {
        public int BusId { get; set; }
        public string BusNumber { get; set; }
        public string BusName { get; set; }
        public int BusTypeId { get; set; }
        public int OperatorId { get; set; }
        public int TotalSeats { get; set; }
        public bool IsActive { get; set; }
    }
}
