namespace FastXBusBooking.Models.DTOs
{
    public class BusResponseDto
    {
        public int BusId { get; set; }
        public string BusName { get; set; }
        public string BusNumber { get; set; }
        public int BusTypeId { get; set; }
        public string BusTypeName { get; set; }   // from navigation property
        public int OperatorId { get; set; }
        public string OperatorName { get; set; }  // from navigation property
        public int TotalSeats { get; set; }
        public bool IsActive { get; set; }
    }
}
