using System.ComponentModel.DataAnnotations;

namespace BookMyShowBackend.Models
{
    public class Address
    {
        public required string City { get; set; } = string.Empty;
        public required string District { get; set; } = string.Empty;

    }
}
