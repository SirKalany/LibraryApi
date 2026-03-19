using LibraryApi.Models;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers;

// CONCEPT: Controller — maps HTTP requests to C# methods
// [ApiController]   → enables automatic model validation and error responses
// [Route]           → sets the URL prefix for all methods in this class

[ApiController]
[Route("api/[controller]")]   // → all routes start with /api/books
public class BooksController : ControllerBase
{
    // CONCEPT: Dependency Injection (DI)
    // We don't create the service ourselves — ASP.NET injects it via the constructor.
    // This is one of the most important patterns in .NET.
    private readonly LibraryService _library;

    public BooksController(LibraryService library)
    {
        _library = library;
    }

    // ── GET /api/books ──────────────────────────────────────
    // CONCEPT: HTTP GET — read data, no body needed
    [HttpGet]
    public IActionResult GetAll([FromQuery] string? genre)
    {
        // [FromQuery] reads an optional ?genre=Fiction from the URL
        if (genre != null && Enum.TryParse<Genre>(genre, ignoreCase: true, out var g))
            return Ok(_library.GetByGenre(g));

        return Ok(_library.GetAll());
    }

    // ── GET /api/books/{id} ─────────────────────────────────
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var book = _library.GetById(id);

        // 📌 CONCEPT: HTTP status codes
        // 200 OK        → found it, here it is
        // 404 Not Found → nothing here
        return book != null ? Ok(book) : NotFound();
    }

    // ── POST /api/books ─────────────────────────────────────
    // CONCEPT: HTTP POST — create a new resource
    // [FromBody] reads the JSON body the client sent
    [HttpPost]
    public IActionResult Create([FromBody] CreateBookRequest req)
    {
        var book = _library.Add(req.Title, req.Author, req.Genre, req.Year);

        // 201 Created — with a Location header pointing to the new resource
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
    }

    // ── PUT /api/books/{id}/checkout ────────────────────────
    // CONCEPT: HTTP PUT/PATCH — update an existing resource
    [HttpPut("{id}/checkout")]
    public IActionResult CheckOut(int id)
    {
        return _library.CheckOut(id) ? Ok() : BadRequest("Book not found or already checked out.");
    }

    // ── PUT /api/books/{id}/return ──────────────────────────
    [HttpPut("{id}/return")]
    public IActionResult Return(int id)
    {
        return _library.Return(id) ? Ok() : BadRequest("Book not found or not checked out.");
    }

    // ── GET /api/books/{id}/reviews ─────────────────────────
    [HttpGet("{id}/reviews")]
    public IActionResult GetReviews(int id)
    {
        var reviews = _library.GetReviews(id);
        return reviews != null ? Ok(reviews) : NotFound();
    }

    // ── POST /api/books/{id}/reviews ────────────────────────
    [HttpPost("{id}/reviews")]
    public IActionResult AddReview(int id, [FromBody] CreateReviewRequest req)
    {
        try
        {
            var review = _library.AddReview(id, req.ReviewerName, req.Rating, req.Comment);
            return review != null ? Ok(review) : NotFound();
        }
        catch (ArgumentOutOfRangeException ex)
        {
            // 400 Bad Request — client sent invalid data
            return BadRequest(ex.Message);
        }
    }

    // ── GET /api/books/stats ─────────────────────────────────
    [HttpGet("stats")]
    public IActionResult GetStats() => Ok(_library.GetStats());
}