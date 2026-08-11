using System.ComponentModel.DataAnnotations;

namespace BookMyShowBackend.Models
{
    public class Movies
    {
        public required string Id { get; set; } = string.Empty;
        public required string Title { get; set; } = string.Empty;
        public required string Description { get; set; } = string.Empty;
        public required int Duration { get; set; } = 0;
        public required ICollection<Languages> Languages { get; set; } = new List<Languages>();
        public required string GenreId { get; set; } = string.Empty;
        public Genres Genre { get; set; } = null!;
        public required string PosterUrl { get; set;  } = string.Empty;
        public required string OrganizerId {  get; set; } = string.Empty;
        public required DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
