using Core.Persistence.Repositories;
using Core.Security.Entities;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Persistence.Context;

namespace MovieAPI.Persistence.Repositories;

public class UserRepository : EfRepositoryBase<User, BaseDbContext>, IUserRepository
{
    public UserRepository(BaseDbContext context) : base(context)
    {
    }
}