using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieSite.Data;
using MovieSite.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MovieSite.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class RedirectController : ControllerBase
	{
		private readonly AppDbContext _context;

		public RedirectController(AppDbContext context)
		{
			_context = context;
		}

		// GET: api/redirect
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Redirect>>> GetRedirects()
		{
			return await _context.Redirects.ToListAsync();
		}

		// GET: api/redirect/5
		[HttpGet("{id}")]
		public async Task<ActionResult<Redirect>> GetRedirect(int id)
		{
			var redirect = await _context.Redirects.FindAsync(id);
			if (redirect == null) return NotFound();
			return redirect;
		}

		// POST: api/redirect
		[HttpPost]
		public async Task<ActionResult<Redirect>> PostRedirect(Redirect redirect)
		{
			_context.Redirects.Add(redirect);
			await _context.SaveChangesAsync();
			return CreatedAtAction(nameof(GetRedirect), new { id = redirect.Id }, redirect);
		}

		// PUT: api/redirect/5
		[HttpPut("{id}")]
		public async Task<IActionResult> PutRedirect(int id, Redirect redirect)
		{
			if (id != redirect.Id) return BadRequest();
			_context.Entry(redirect).State = EntityState.Modified;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		// DELETE: api/redirect/5
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteRedirect(int id)
		{
			var redirect = await _context.Redirects.FindAsync(id);
			if (redirect == null) return NotFound();
			_context.Redirects.Remove(redirect);
			await _context.SaveChangesAsync();
			return NoContent();
		}

		// GET: api/redirect/execute?path=/download/1 (for redirecting)
		[HttpGet("execute")]
		public async Task<IActionResult> ExecuteRedirect(string path)
		{
			var redirect = await _context.Redirects.FirstOrDefaultAsync(r => r.OriginalPath == path);
			if (redirect == null) return NotFound();
			return Redirect(redirect.TargetUrl);
		}

	}
}
