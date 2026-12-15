namespace MovieArchive.Domain.Tests;

using MovieArchive.Domain.Entities;
using Xunit;

public class MovieTests
{
    [Fact]
    public void CreateMovie_WithValidData_ShouldSetProperties()
    {
        // Arrange
        int id = 1;
        string title = "Jurassic Park";
        int year = 1993;

        // Act
        var movie = new Movie(id, title, year);

        // Assert
        Assert.Equal(id, movie.Id);
        Assert.Equal(title, movie.Title);
        Assert.Equal(year, movie.Year);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\n")]
    public void CreateMovie_WithEmptyTitle_ShouldThrowArgumentException(string? title)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => new Movie(1, title!, 1995)
        );
    }

    [Theory]
    [InlineData(1700)]
    [InlineData(1800)]
    [InlineData(1887)]
    public void CreateMovie_WithInvalidYear_ShouldThrowArgumentOutOfRangeException(int year)
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Movie(1, "Test", year)
        );
    }

    [Fact]
    public void CreateMovie_WithCurrentYear_ShouldSetYear()
    {
        // Arrange
        int year = DateTime.Now.Year;

        // Act
        var movie = new Movie(1, "Test", year);

        // Assert
        Assert.Equal(year, movie.Year);
    }

    [Fact]
    public void CreateMovie_WithFutureYear_ShouldThrowArgumentOutOfRangeException()
    {
        // Arrange
        int year = DateTime.Now.Year + 1;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Movie(1, "Test", year)
        );
    }

    [Theory]
    [InlineData(1888)]
    [InlineData(1889)]
    [InlineData(1980)]
    [InlineData(1990)]
    [InlineData(2000)]
    [InlineData(2010)]
    [InlineData(2020)]
    public void CreateMovie_WithValidYear_ShouldSetYear(int year)
    {
        // Act
        var movie = new Movie(1, "Test", year);

        // Assert
        Assert.Equal(year, movie.Year);
    }

    [Theory]
    [InlineData(1888, 1880)]
    [InlineData(1980, 1980)]
    [InlineData(1986, 1980)]
    [InlineData(1989, 1980)]
    [InlineData(1990, 1990)]
    [InlineData(1993, 1990)]
    [InlineData(1999, 1990)]
    [InlineData(2000, 2000)]
    [InlineData(2026, 2020)]
    public void Movie_WithReleaseYear_ShouldReturnExpectedDecade(
        int year, int expectedDecade)
    {
        // Act
        var movie = new Movie(1, "Test", year);

        // Assert
        Assert.Equal(expectedDecade, movie.Decade);
    }
}
