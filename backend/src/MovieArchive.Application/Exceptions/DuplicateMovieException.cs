namespace MovieArchive.Application.Exceptions;

public class DuplicateMovieException(int id)
    : Exception($"A movie with ID {id} already exists.")
{
    public int MovieId { get; } = id;
}