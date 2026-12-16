namespace MovieArchive.Application.Interfaces;

using MovieArchive.Domain.Entities;
public interface IMovieRepository
{
    void AddMovie(Movie movie);
    Movie? GetById(int id);
    IReadOnlyCollection<Movie> GetMovies();
}