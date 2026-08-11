using System.ComponentModel.DataAnnotations;

namespace BookMyShowBackend.Models
{
    public class Languages
    {
        public required string Id { get; set; } = string.Empty;
        public required string Name { get; set; } = string.Empty;
        public ICollection<Movies> Movies { get; set; } = [];
    }
}
