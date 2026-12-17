namespace MovieArchive.Application.Tests;

using MovieArchive.Application.Interfaces;
using MovieArchive.Application.Services;
using MovieArchive.Domain.Entities;
using Moq;

public class MovieServiceTests
{
    [Fact]
    public void GetMovieById_WithExistingId_ShouldReturnMovie()
    {
        // Arrange
        var movie = new Movie(1, "2001: A Space Odyssey", 1968);

        var repositoryMock = new Mock<IMovieRepository>();

        repositoryMock
            .Setup(r => r.GetById(1))
            .Returns(movie);

        var service = new MovieService(repositoryMock.Object);

        // Act
        var result = service.GetMovieById(1);

        // Assert
        Assert.Same(movie, result);

        repositoryMock.Verify(
            r => r.GetById(1),
            Times.Once()
        );
    }

    [Fact]
    public void GetMovieById_WithNonExistingId_ShouldReturnNull()
    {
        // Arrange
        var repositoryMock = new Mock<IMovieRepository>();

        repositoryMock
            .Setup(r => r.GetById(1))
            .Returns((Movie?)null);

        var service = new MovieService(repositoryMock.Object);

        // Act
        var result = service.GetMovieById(1);

        // Assert
        Assert.Null(result);
        repositoryMock.Verify(
            r => r.GetById(1),
            Times.Once()
        );
    }

    [Fact]
    public void GetMovies_ShouldReturnAllMovies()
    {
        // Arrange
        var repositoryMock = new Mock<IMovieRepository>();

        repositoryMock
            .Setup(r => r.GetMovies())
            .Returns(new List<Movie>()
            {
               new(1, "2001: A Space Odyssey", 1968),
               new(2, "The Shinning", 1980),
               new(3, "Eyes Wide Shut", 1999)
            });

        var service = new MovieService(repositoryMock.Object);

        // Act
        var result = service.GetMovies();

        // Assert
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public void CreateMovie_WithValidData_ShouldAddMovie()
    {
        // Arrange
        var repositoryMock = new Mock<IMovieRepository>();
        var service = new MovieService(repositoryMock.Object);

        // Act
        var result = service.CreateMovie(1, "The Shining", 1980);

        // Assert
        Assert.Equal(1, result.Id);
        Assert.Equal("The Shining", result.Title);
        Assert.Equal(1980, result.Year);

        repositoryMock.Verify(
            r => r.AddMovie(result),
            Times.Once()
        );
    }

    [Fact]
    public void CreateMovie_WithInvalidTitle_ShouldNotCallRepository()
    {
        // Arrange
        var repositoryMock = new Mock<IMovieRepository>();
        var movieService = new MovieService(repositoryMock.Object);

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => movieService.CreateMovie(1, " ", 2000)
        );

        repositoryMock.Verify(
            r => r.AddMovie(It.IsAny<Movie>()),
            Times.Never()
        );
    }

    [Fact]
    public void GetMovies_WithDecade_ShouldReturnOnlyMatchingMovies()
    {
        // Arrange
        var repositoryMock = new Mock<IMovieRepository>();
        repositoryMock
            .Setup(r => r.GetMovies())
            .Returns(
            [
               new(1, "The Terminator", 1984),
               new(2, "Terminator 2: Judgment Day", 1991),
               new(3, "Terminator 3: Rise of the Machines", 2003),
               new(4, "RoboCop", 1987)
            ]);

        var service = new MovieService(repositoryMock.Object);

        // Act
        var result = service.GetMovies(1980);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, movie => Assert.Equal(1980, movie.Decade));
    }

    [Fact]
    public void GetMovies_WithDecadeWithoutMovies_ShouldReturnEmptyCollection()
    {
        // Arrange
        var repositoryMock = new Mock<IMovieRepository>();
        repositoryMock
            .Setup(r => r.GetMovies())
            .Returns([]);

        var service = new MovieService(repositoryMock.Object);

        // Act
        var result = service.GetMovies(1990);

        // Assert
        Assert.Empty(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1980)]
    [InlineData(1986)]
    [InlineData(1993)]
    [InlineData(2005)]
    public void GetMovies_WithInvalidDecade_ShouldThrowArgumentException(int decade)
    {
        // Arrange
        var repositoryMock = new Mock<IMovieRepository>();
        repositoryMock
            .Setup(r => r.GetMovies())
            .Returns([]);

        var service = new MovieService(repositoryMock.Object);

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => service.GetMovies(decade)
        );

        repositoryMock.Verify(
            r => r.GetMovies(),
            Times.Never
        );
    }
}