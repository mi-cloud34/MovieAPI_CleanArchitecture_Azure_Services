using Core.Persistence.Repositories;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Persistence.Context;

namespace MovieAPI.Persistence.Repositories;

public class MovieRepository : EfRepositoryBase<Movie, BaseDbContext>, IMovieRepository
{
    public MovieRepository(BaseDbContext context) : base(context)
    {
    }
}