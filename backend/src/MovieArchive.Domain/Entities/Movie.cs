namespace MovieArchive.Domain.Entities;

public class Movie
{
    private const int MinimumReleaseYear = 1888;
    public int Id { get; }
    public string Title { get; }
    public int Year { get; }

    public int Decade
    {
        get
        {
            return (this.Year / 10) * 10;
        }
    }

    public Movie(int id, string title, int year)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException(
                "Movie title cannot be empty or whitespace.",
                nameof(title)
            );
        }

        if (year < MinimumReleaseYear || year > DateTime.Now.Year)
        {
            throw new ArgumentOutOfRangeException(
                nameof(year),
                year,
                $"Movie release year must be between " +
                $"{MinimumReleaseYear} and {DateTime.Now.Year}."
            );
        }

        Id = id;
        Title = title;
        Year = year;
    }
}