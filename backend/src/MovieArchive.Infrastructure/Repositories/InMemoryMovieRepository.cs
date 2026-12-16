namespace MovieArchive.Infrastructure.Repositories;

using MovieArchive.Application.Interfaces;
using MovieArchive.Domain.Entities;

using System.Collections.Concurrent;

public class InMemoryMovieRepository : IMovieRepository
{
    private readonly ConcurrentDictionary<int, Movie> _movies = new();

    public void AddMovie(Movie movie)
    {
        if (!_movies.TryAdd(movie.Id, movie))
        {
            throw new ArgumentException(
                $"A movie with ID {movie.Id} already exists.",
                nameof(movie)
            );
        }
    }

    public Movie? GetById(int id)
    {
        _movies.TryGetValue(id, out Movie? movie);
        return movie;
    }

    public IReadOnlyCollection<Movie> GetMovies()
    {
        return _movies.Values.ToList<Movie>();
    }
}