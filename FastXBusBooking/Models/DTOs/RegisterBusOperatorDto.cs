namespace FastXBusBooking.Models.DTOs
{
    public class RegisterBusOperatorDto
    {
        public string OperatorName { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Address { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
    }
}
