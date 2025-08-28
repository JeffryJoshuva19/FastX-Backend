namespace FastXBusBooking.Models.DTOs
{
    public class BusRequestDto
    {
        public int OperatorId { get; set; }
        public string BusName { get; set; }
        public string BusNumber { get; set; }
        public int BusTypeId { get; set; }
        public int TotalSeats { get; set; }
        public bool IsActive { get; set; }
    }
}
