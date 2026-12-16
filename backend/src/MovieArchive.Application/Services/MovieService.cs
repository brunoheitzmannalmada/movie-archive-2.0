namespace MovieArchive.Application.Services;

using MovieArchive.Application.Interfaces;
using MovieArchive.Domain.Entities;

public class MovieService(IMovieRepository movieRepository)
{
    private readonly IMovieRepository _movieRepository = movieRepository;

    public Movie CreateMovie(int id, string title, int year)
    {
        var movie = new Movie(id, title, year);

        _movieRepository.AddMovie(movie);

        return movie;
    }

    public Movie? GetMovieById(int id) => _movieRepository.GetById(id);

    public IReadOnlyCollection<Movie> GetMovies() => _movieRepository.GetMovies();
}