using Core.Persistence.Repositories;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Persistence.Context;

namespace MovieAPI.Persistence.Repositories;

public class RelatedMovieRepository : EfRepositoryBase<RelatedMovie, BaseDbContext>, IRelatedMovieRepository
{
    public RelatedMovieRepository(BaseDbContext context) : base(context)
    {
    }
}