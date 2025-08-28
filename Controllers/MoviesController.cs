using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieSite.Data;
using MovieSite.Models;

namespace MovieSite.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public MoviesController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: api/movies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Movie>>> GetMovies()
        {
            return await _context.Movies
                .Include(m => m.Category)
                .Include(m => m.Genre)
                .ToListAsync();
        }

        // GET: api/movies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Movie>> GetMovie(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.Category)
                .Include(m => m.Genre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
                return NotFound();

            return movie;
        }

        // GET: api/movies/bycategory?name=Bollywood
        [HttpGet("bycategory")]
        public async Task<ActionResult<IEnumerable<Movie>>> GetByCategory(string name)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == name);
            if (category == null) return NotFound();

            return await _context.Movies
                .Where(m => m.CategoryId == category.Id)
                .Include(m => m.Category)
                .Include(m => m.Genre)
                .ToListAsync();
        }

        // GET: api/movies/bygenre?name=Action
        [HttpGet("bygenre")]
        public async Task<ActionResult<IEnumerable<Movie>>> GetByGenre(string name)
        {
            var genre = await _context.Genres.FirstOrDefaultAsync(g => g.Name == name);
            if (genre == null) return NotFound();

            return await _context.Movies
                .Where(m => m.GenreId == genre.Id)
                .Include(m => m.Category)
                .Include(m => m.Genre)
                .ToListAsync();
        }

        // GET: api/movies/imdbtop
        [HttpGet("imdbtop")]
        public async Task<ActionResult<IEnumerable<Movie>>> GetImdbTop()
        {
            return await _context.Movies
                .OrderByDescending(m => m.ImdbRating)
                .Take(20)
                .Include(m => m.Category)
                .Include(m => m.Genre)
                .ToListAsync();
        }

        // GET: api/movies/search?query=spiderman
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Movie>>> Search(string query)
        {
            return await _context.Movies
                .Where(m => m.Title.Contains(query) || m.Description.Contains(query))
                .Include(m => m.Category)
                .Include(m => m.Genre)
                .ToListAsync();
        }

        // POST: api/movies
        [HttpPost]
        public async Task<ActionResult<Movie>> PostMovie([FromForm] Movie movie, IFormFile? poster, IFormFile? trailer)
        {
            if (poster != null)
            {
                var postersPath = Path.Combine(_environment.WebRootPath, "uploads/posters");
                Directory.CreateDirectory(postersPath);
                var posterFileName = Guid.NewGuid() + Path.GetExtension(poster.FileName);
                var posterPath = Path.Combine(postersPath, posterFileName);
                using (var stream = new FileStream(posterPath, FileMode.Create))
                {
                    await poster.CopyToAsync(stream);
                }
                movie.PosterUrl = $"/uploads/posters/{posterFileName}";
            }

            if (trailer != null)
            {
                var trailersPath = Path.Combine(_environment.WebRootPath, "uploads/trailers");
                Directory.CreateDirectory(trailersPath);
                var trailerFileName = Guid.NewGuid() + Path.GetExtension(trailer.FileName);
                var trailerPath = Path.Combine(trailersPath, trailerFileName);
                using (var stream = new FileStream(trailerPath, FileMode.Create))
                {
                    await trailer.CopyToAsync(stream);
                }
                movie.TrailerUrl = $"/uploads/trailers/{trailerFileName}";
            }

            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);
        }

        // PUT: api/movies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(int id, [FromForm] Movie updatedMovie, IFormFile? poster, IFormFile? trailer)
        {
            if (id != updatedMovie.Id) return BadRequest();

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            // Update simple fields
            movie.Title = updatedMovie.Title;
            movie.Description = updatedMovie.Description;
            movie.Year = updatedMovie.Year;
            movie.ImdbRating = updatedMovie.ImdbRating;
            movie.DownloadLink = updatedMovie.DownloadLink;
            movie.CategoryId = updatedMovie.CategoryId;
            movie.GenreId = updatedMovie.GenreId;

            // Poster upload
            if (poster != null)
            {
                if (!string.IsNullOrEmpty(movie.PosterUrl))
                {
                    var oldPath = Path.Combine(_environment.WebRootPath, movie.PosterUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var postersPath = Path.Combine(_environment.WebRootPath, "uploads/posters");
                var posterFileName = Guid.NewGuid() + Path.GetExtension(poster.FileName);
                var posterPath = Path.Combine(postersPath, posterFileName);
                using (var stream = new FileStream(posterPath, FileMode.Create))
                {
                    await poster.CopyToAsync(stream);
                }
                movie.PosterUrl = $"/uploads/posters/{posterFileName}";
            }

            // Trailer upload
            if (trailer != null)
            {
                if (!string.IsNullOrEmpty(movie.TrailerUrl))
                {
                    var oldPath = Path.Combine(_environment.WebRootPath, movie.TrailerUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var trailersPath = Path.Combine(_environment.WebRootPath, "uploads/trailers");
                var trailerFileName = Guid.NewGuid() + Path.GetExtension(trailer.FileName);
                var trailerPath = Path.Combine(trailersPath, trailerFileName);
                using (var stream = new FileStream(trailerPath, FileMode.Create))
                {
                    await trailer.CopyToAsync(stream);
                }
                movie.TrailerUrl = $"/uploads/trailers/{trailerFileName}";
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/movies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            // Delete poster
            if (!string.IsNullOrEmpty(movie.PosterUrl))
            {
                var path = Path.Combine(_environment.WebRootPath, movie.PosterUrl.TrimStart('/'));
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            // Delete trailer
            if (!string.IsNullOrEmpty(movie.TrailerUrl))
            {
                var path = Path.Combine(_environment.WebRootPath, movie.TrailerUrl.TrimStart('/'));
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
