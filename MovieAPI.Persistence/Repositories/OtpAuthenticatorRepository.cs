using Core.Persistence.Repositories;
using Core.Security.Entities;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Persistence.Context;


namespace MovieAPI.Persistence.Repositories;

public class OtpAuthenticatorRepository : EfRepositoryBase<OtpAuthenticator, BaseDbContext>, IOtpAuthenticatorRepository
{
    public OtpAuthenticatorRepository(BaseDbContext context) : base(context)
    {
    }
}