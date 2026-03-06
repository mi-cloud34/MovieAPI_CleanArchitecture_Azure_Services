using Core.Persistence.Repositories;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Persistence.Context;

namespace MovieAPI.Persistence.Repositories;

public class CastRepository : EfRepositoryBase<Cast, BaseDbContext>, ICastRepository
{
    public CastRepository(BaseDbContext context) : base(context)
    {
    }
}