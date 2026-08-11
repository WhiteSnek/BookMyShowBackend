using System.ComponentModel.DataAnnotations;

namespace BookMyShowBackend.Models
{
    public class Cinemas
    {
        public required string Id { get; set; } = string.Empty;
        public required string Name { get; set; } = string.Empty;
        public required Address Address { get; set; } = new Address();
    }


}
