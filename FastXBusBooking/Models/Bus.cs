namespace FastXBusBooking.Models
{
    public class Bus
    {
        public int BusId { get; set; }
        public int OperatorId { get; set; }
        public BusOperator Operator { get; set; }
        public string BusName { get; set; }
        public string BusNumber { get; set; }
        public int BusTypeId { get; set; }
        public BusTypeMaster BusType { get; set; }
        public int TotalSeats { get; set; }
        public bool IsActive { get; set; }

    }
}
