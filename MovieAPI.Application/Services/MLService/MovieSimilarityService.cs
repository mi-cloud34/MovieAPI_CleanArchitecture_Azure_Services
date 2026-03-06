using Microsoft.ML;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Movies.Dtos.MLMovieDto;

public class MovieSimilarityService : IMovieSimilarityService
{
    private readonly MLContext _mlContext = new();

    public List<Movie> GetSimilarMovies(
        Movie selectedMovie,
        List<Movie> allMovies,
        int topN = 10)
    {
        // 1️⃣ ML input hazırlığı
        var data = allMovies.Select(m => new MovieMLInput
        {
            MovieId = m.MovieId,
            Text = BuildText(m)
        }).ToList();

        var dataView = _mlContext.Data.LoadFromEnumerable(data);

        // 2️⃣ Text → Feature vector
        var pipeline = _mlContext.Transforms.Text
            .FeaturizeText(
                outputColumnName: "Features",
                inputColumnName: nameof(MovieMLInput.Text));

        var model = pipeline.Fit(dataView);
        var transformed = model.Transform(dataView);

        // 3️⃣ Vector’ları al
        var vectors = _mlContext.Data
            .CreateEnumerable<MovieMLVector>(transformed, reuseRowObject: false)
            .ToList();

        var targetVector = vectors.First(v => v.MovieId == selectedMovie.MovieId);

        // 4️⃣ Cosine similarity
        var similarMovies = vectors
            .Where(v => v.MovieId != selectedMovie.MovieId)
            .Select(v => new
            {
                MovieId = v.MovieId,
                Score = CosineSimilarity(targetVector.Features, v.Features)
            })
            .OrderByDescending(x => x.Score)
            .Take(topN)
            .Select(x => allMovies.First(m => m.MovieId == x.MovieId))
            .ToList();

        return similarMovies;
    }

    // 🔹 Movie → Text
    private static string BuildText(Movie movie)
    {
        return string.Join(" ", new[]
        {
            movie.Title,
            movie.Description,
            movie.Category.CategoryName,
            movie.CreatedYear
        }.Where(x => !string.IsNullOrWhiteSpace(x)));
    }

    // 🔹 Cosine Similarity
    private static float CosineSimilarity(float[] v1, float[] v2)
    {
        float dot = 0f;
        float mag1 = 0f;
        float mag2 = 0f;

        for (int i = 0; i < v1.Length; i++)
        {
            dot += v1[i] * v2[i];
            mag1 += v1[i] * v1[i];
            mag2 += v2[i] * v2[i];
        }

        return dot / (float)(Math.Sqrt(mag1) * Math.Sqrt(mag2));
    }
}
