namespace FastXBusBooking.Models
{
    public class BusOperator
    {
        public int OperatorId { get; set; }
        public int UserId { get; set; }         // ✅ Add this
        public User User { get; set; }

        public string OperatorName { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }

        public string PasswordHash { get; set; }
        public string Address { get; set; }
        public string Status { get; set; }


    }
}
