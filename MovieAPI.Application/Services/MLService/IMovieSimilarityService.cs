using MovieApi.Domain.Entities;

public interface IMovieSimilarityService
{
    List<Movie> GetSimilarMovies(Movie selectedMovie, List<Movie> allMovies, int topN = 10);
}