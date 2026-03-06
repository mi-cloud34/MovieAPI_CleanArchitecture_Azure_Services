using Core.Persistence.Repositories;
using Core.Security.Entities;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Persistence.Context;


namespace MovieAPI.Persistence.Repositories;

public class RefreshTokenRepository : EfRepositoryBase<RefreshToken, BaseDbContext>, IRefreshTokenRepository
{
    public RefreshTokenRepository(BaseDbContext context) : base(context)
    {
    }
}