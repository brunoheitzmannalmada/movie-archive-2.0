namespace MovieArchive.Infrastructure.Repositories;

using MovieArchive.Application.Interfaces;
using MovieArchive.Domain.Entities;
using MovieArchive.Application.Exceptions;

using System.Collections.Concurrent;

public class InMemoryMovieRepository : IMovieRepository
{
    private readonly ConcurrentDictionary<int, Movie> _movies = new();

    public void AddMovie(Movie movie)
    {
        if (!_movies.TryAdd(movie.Id, movie))
        {
            throw new DuplicateMovieException(movie.Id);
        }
    }

    public Movie? GetById(int id)
    {
        _movies.TryGetValue(id, out Movie? movie);
        return movie;
    }

    public IReadOnlyCollection<Movie> GetMovies() => [.. _movies.Values];
}