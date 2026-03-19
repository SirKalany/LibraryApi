using LibraryApi.Models;

namespace LibraryApi.Services;

// 📌 CONCEPT: In a Web API, services return DATA, not Console output.
// The controller decides what HTTP response to send.

public class LibraryService
{
    private readonly List<Book> _books = new();
    private int _nextId = 1;

    public LibraryService()
    {
        // Seed data so the API has something to return immediately
        Seed();
    }

    private void Seed()
    {
        Add("Dune", "Frank Herbert", Genre.Fiction, 1965);
        Add("A Brief History of Time", "Stephen Hawking", Genre.Science, 1988);
        Add("Sapiens", "Yuval Harari", Genre.History, 2011);
        Add("The Hobbit", "J.R.R. Tolkien", Genre.Fantasy, 1937);
        Add("Clean Code", "Robert Martin", Genre.NonFiction, 2008);
        Add("The Martian", "Andy Weir", Genre.Science, 2011);

        AddReview(1, "Alice", 5, "An absolute masterpiece of sci-fi worldbuilding.");
        AddReview(1, "Bob", 4, "Dense but worth every page.");
        AddReview(2, "Carol", 5, "Changed how I think about time and space.");
        AddReview(4, "Dave", 5, "A timeless classic. Perfect for all ages.");
        AddReview(5, "Eve", 4, "Essential reading for any developer.");
        AddReview(6, "Grace", 5, "Funny and gripping — couldn't put it down.");
    }

    // ── Books ──────────────────────────────────────────────

    public List<Book> GetAll() => _books.OrderBy(b => b.Author).ToList();

    public List<Book> GetByGenre(Genre genre) =>
        _books.Where(b => b.Genre == genre).OrderBy(b => b.Title).ToList();

    public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

    public Book Add(string title, string author, Genre genre, int year)
    {
        var book = new Book(_nextId++, title, author, genre, year);
        _books.Add(book);
        return book;
    }

    // 📌 CONCEPT: Returning a bool to signal success/failure to the controller
    public bool CheckOut(int id)
    {
        var book = GetById(id);
        if (book == null || !book.IsAvailable) return false;
        book.IsAvailable = false;
        return true;
    }

    public bool Return(int id)
    {
        var book = GetById(id);
        if (book == null || book.IsAvailable) return false;
        book.IsAvailable = true;
        return true;
    }

    // ── Reviews ────────────────────────────────────────────

    public Review? AddReview(int bookId, string reviewerName, int rating, string comment)
    {
        var book = GetById(bookId);
        if (book == null) return null;
        var review = new Review(reviewerName, rating, comment);
        book.Reviews.Add(review);
        return review;
    }

    public List<Review>? GetReviews(int bookId)
    {
        var book = GetById(bookId);
        return book?.Reviews.OrderByDescending(r => r.Rating).ToList();
    }

    // ── Stats ──────────────────────────────────────────────

    public object GetStats() => new
    {
        Total = _books.Count,
        Available = _books.Count(b => b.IsAvailable),
        CheckedOut = _books.Count(b => !b.IsAvailable),
        ByGenre = _books.GroupBy(b => b.Genre)
                           .ToDictionary(g => g.Key.ToString(), g => g.Count()),
        TopRated = _books
                        .Where(b => b.AverageRating != null)
                        .OrderByDescending(b => b.AverageRating)
                        .Take(3)
                        .Select(b => new { b.Title, b.Author, Rating = b.AverageRating })
    };
}