using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieCatalogAPI.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        [Range(1888, 2025)] // Basic validation for release year
        public int ReleaseYear { get; set; }

        public int DirectorId { get; set; }

        public Director Director { get; set; }
    }
}