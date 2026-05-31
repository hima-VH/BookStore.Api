using BookStore.Api.Data;
using BookStore.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext db;

    public HomeController(AppDbContext db)
    {
        this.db = db;
    }

    public async Task<IActionResult> Index()
    {
        var books = await db.Books
            .Include(book => book.Genre)
            .OrderBy(book => book.Title)
            .ToListAsync();

        return View("~/Views/Books/Index.cshtml", books);
    }

    public async Task<IActionResult> Create()
    {
        await LoadGenres();

        return View("~/Views/Books/Form.cshtml", new Book
        {
            Title = string.Empty,
            Author = string.Empty
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (!ModelState.IsValid)
        {
            await LoadGenres();

            return View("~/Views/Books/Form.cshtml", book);
        }

        db.Books.Add(book);
        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var book = await db.Books.FindAsync(id);

        if (book is null)
        {
            return NotFound();
        }

        await LoadGenres();

        return View("~/Views/Books/Form.cshtml", book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book request)
    {
        if (id != request.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await LoadGenres();

            return View("~/Views/Books/Form.cshtml", request);
        }

        var book = await db.Books.FindAsync(id);

        if (book is null)
        {
            return NotFound();
        }

        book.Title = request.Title;
        book.Author = request.Author;
        book.GenreId = request.GenreId;
        book.Price = request.Price;
        book.PublishedDate = request.PublishedDate;

        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await db.Books.FindAsync(id);

        if (book is null)
        {
            return NotFound();
        }

        db.Books.Remove(book);
        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadGenres()
    {
        ViewBag.Genres = await db.Genres
            .OrderBy(genre => genre.Name)
            .Select(genre => new SelectListItem
            {
                Value = genre.Id.ToString(),
                Text = genre.Name
            })
            .ToListAsync();
    }
}
