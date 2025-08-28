using System.ComponentModel.DataAnnotations;

namespace MovieSite.Models
{
    public class Movie
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        public int Year { get; set; }
        public double ImdbRating { get; set; }
        public string PosterUrl { get; set; } // Path to uploaded poster
        public string TrailerUrl { get; set; } // Path to uploaded trailer
        public string DownloadLink { get; set; } // External or redirect link
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public int GenreId { get; set; }
        public Genre Genre { get; set; }
    }
}
