namespace LibraryApi.Models;

// CONCEPT: DTO (Data Transfer Object)
// Instead of accepting a full Book object from the client (which includes Id, Reviews, etc.
// that the client shouldn't set), we define a small "shape" for each request.

// Used for POST /books
public record CreateBookRequest(
    string Title,
    string Author,
    Genre Genre,
    int Year
);

// Used for POST /books/{id}/reviews
public record CreateReviewRequest(
    string ReviewerName,
    int Rating,
    string Comment
);