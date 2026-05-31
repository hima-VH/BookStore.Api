using BookStore.Api.Data;
using BookStore.Api.Dtos;
using BookStore.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Controllers;

[ApiController]
[Route("genres")]
public class GenresController : ControllerBase
{
    private readonly AppDbContext db;

    public GenresController(AppDbContext db)
    {
        this.db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<Genre>>> GetGenres()
    {
        return await db.Genres.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Genre>> GetGenre(int id)
    {
        var genre = await db.Genres.FindAsync(id);

        if (genre is null)
        {
            return NotFound();
        }

        return Ok(genre);
    }

    [HttpPost]
    public async Task<ActionResult<Genre>> CreateGenre(CreateGenreDto request)
    {
        var genre = new Genre
        {
            Name = request.Name
        };

        db.Genres.Add(genre);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetGenre), new { id = genre.Id }, genre);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateGenre(int id, UpdateGenreDto request)
    {
        var genre = await db.Genres.FindAsync(id);

        if (genre is null)
        {
            return NotFound();
        }

        genre.Name = request.Name;

        await db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteGenre(int id)
    {
        var genre = await db.Genres.FindAsync(id);

        if (genre is null)
        {
            return NotFound();
        }

        db.Genres.Remove(genre);
        await db.SaveChangesAsync();

        return NoContent();
    }
}
