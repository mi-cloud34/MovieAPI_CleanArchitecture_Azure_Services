
using Core.Persistence.Repositories;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Persistence.Context;

namespace MovieAPI.Persistence.Repositories;

public class SeriesRepository : EfRepositoryBase<Serie, BaseDbContext>, ISerieRepository
{
    public SeriesRepository(BaseDbContext context) : base(context)
    {
    }
}