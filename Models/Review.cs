namespace LibraryApi.Models;

public record Review
{
    public string ReviewerName { get; init; }
    public int Rating { get; init; }
    public string Comment { get; init; }
    public DateTime PostedAt { get; init; }

    public Review(string reviewerName, int rating, string comment)
    {
        if (rating < 1 || rating > 5)
            throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 1 and 5.");
        if (string.IsNullOrWhiteSpace(reviewerName))
            throw new ArgumentException("Reviewer name cannot be empty.", nameof(reviewerName));

        ReviewerName = reviewerName.Trim();
        Rating = rating;
        Comment = comment.Trim();
        PostedAt = DateTime.Now;
    }

    public string Stars => new string('★', Rating) + new string('☆', 5 - Rating);
}