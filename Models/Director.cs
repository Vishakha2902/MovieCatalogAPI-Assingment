using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MovieCatalogAPI.Models
{
    public class Director
    {
        public int Id { get; set; }

         [Required]
        public string Name { get; set; }

        [JsonIgnore]
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}