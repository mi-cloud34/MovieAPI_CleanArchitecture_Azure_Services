using Core.Persistence.Repositories;
using Core.Security.Entities;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Persistence.Context;


namespace MovieAPI.Persistence.Repositories;

public class UserImageRepository : EfRepositoryBase<UserImage, BaseDbContext>, IUserImageRepository
{
    public UserImageRepository(BaseDbContext context) : base(context)
    {
    }
}