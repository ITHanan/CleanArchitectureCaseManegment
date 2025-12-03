namespace DomainLayer.Models
{
    public class User
    {
        public  int UserId { get; set; } 
        public required string UserName { get; set; } = string.Empty;
        public required string Password { get; set; }
        public required string Email { get; set; }
        public required string PhoneNumber { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public bool EmailConfirmed { get; set; }
        public required string Role { get; set; }
    }
}
