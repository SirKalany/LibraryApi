namespace LibraryApi.Models;

public interface IDisplayable
{
    void Display();
}

public enum Genre
{
    Fiction,
    NonFiction,
    Science,
    History,
    Fantasy
}

public class Book : IDisplayable
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public Genre Genre { get; set; }
    public int Year { get; set; }
    public bool IsAvailable { get; set; }
    public List<Review> Reviews { get; set; } = new();
    public double? AverageRating => Reviews.Count == 0
        ? null
        : Reviews.Average(r => r.Rating);

    public Book(int id, string title, string author, Genre genre, int year)
    {
        Id = id;
        Title = title;
        Author = author;
        Genre = genre;
        Year = year;
        IsAvailable = true;
    }

    public void Display() { }
    public override string ToString() => $"\"{Title}\" by {Author}";
}