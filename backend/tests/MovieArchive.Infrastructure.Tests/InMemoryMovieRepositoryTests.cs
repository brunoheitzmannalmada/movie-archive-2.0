namespace MovieArchive.Infrastructure.Tests;

using MovieArchive.Infrastructure.Repositories;
using MovieArchive.Domain.Entities;
using MovieArchive.Application.Exceptions;

public class InMemoryMovieRepositoryTests
{
    [Fact]
    public void AddMovie_WithValidMovie_ShouldStoreMovie()
    {
        // Arrange
        var repo = new InMemoryMovieRepository();
        var movie = new Movie(1, "Jurassic Park", 1993);

        // Act
        repo.AddMovie(movie);

        // Assert
        var storedMovie = repo.GetById(movie.Id);

        Assert.Equal(movie, storedMovie);
    }

    [Fact]
    public void AddMovie_WithDuplicateId_ShouldThrowArgumentException()
    {
        // Arrange
        var repo = new InMemoryMovieRepository();
        var terminator = new Movie(1, "The Terminator", 1984);
        var terminator2 = new Movie(1, "Terminator 2: Judgment Day", 1991);

        // Act & Assert
        repo.AddMovie(terminator);

        Assert.Throws<DuplicateMovieException>(
            () => repo.AddMovie(terminator2)
        );
    }

    [Fact]
    public void GetById_WithExistingId_ShouldReturnMovie()
    {
        // Arrange
        var repo = new InMemoryMovieRepository();
        var robocop = new Movie(1, "RoboCop", 1987);

        // Act
        repo.AddMovie(robocop);
        var getRobocop = repo.GetById(1);

        // Assert
        Assert.Equal(robocop, getRobocop);
    }

    [Fact]
    public void GetById_WithNonExistingId_ShouldReturnNull()
    {
        // Arrange
        var repo = new InMemoryMovieRepository();

        // Act
        var movie = repo.GetById(1000);

        // Assert
        Assert.Null(movie);
    }

    [Fact]
    public void GetMovies_WithStoredMovies_ShouldReturnAllMovies()
    {
        // Arrange
        var repo = new InMemoryMovieRepository();
        var terminator = new Movie(1, "The Terminator", 1984);
        var terminator2 = new Movie(2, "Terminator 2: Judgment Day", 1991);
        var robocop = new Movie(3, "RoboCop", 1987);

        // Act
        repo.AddMovie(terminator);
        repo.AddMovie(terminator2);
        repo.AddMovie(robocop);

        // Assert
        var movies = repo.GetMovies();
        Assert.Contains(terminator, movies);
        Assert.Contains(terminator2, movies);
        Assert.Contains(robocop, movies);
        Assert.Equal(3, movies.Count);
    }

    [Fact]
    public void GetMovies_WhenEmpty_ShouldReturnEmptyCollection()
    {
        // Arrange
        var repo = new InMemoryMovieRepository();

        // Act & Assert
        Assert.Empty(repo.GetMovies());
    }
}
