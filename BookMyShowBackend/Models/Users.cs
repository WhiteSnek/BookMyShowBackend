using System.ComponentModel.DataAnnotations;

namespace BookMyShowBackend.Models
{
    public class Users
    {
        public required string Id { get; set; } = string.Empty;
        public required string Fullname { get; set; } = string.Empty;
        public required string Email { get; set; } = string.Empty;
        public required string Password { get; set; } = string.Empty;
        public required Address Address { get; set; } = new Address();
        public required RoleType Role { get; set; } = RoleType.Customer;
    }

    public enum RoleType
    {
        Admin = 0,
        Organizer = 1,
        Customer = 2
    }
}
