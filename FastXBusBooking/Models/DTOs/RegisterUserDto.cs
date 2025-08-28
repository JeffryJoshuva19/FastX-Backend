namespace FastXBusBooking.Models.DTOs
{
    public class RegisterUserDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public int RoleId { get; set; } // 1=Admin, 2=Operator, 3=Customer
    }

}
