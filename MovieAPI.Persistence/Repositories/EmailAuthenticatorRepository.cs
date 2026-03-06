using Core.Persistence.Repositories;
using Core.Security.Entities;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Persistence.Context;


namespace MovieAPI.Persistence.Repositories;

public class EmailAuthenticatorRepository : EfRepositoryBase<EmailAuthenticator, BaseDbContext>,
                                            IEmailAuthenticatorRepository
{
    public EmailAuthenticatorRepository(BaseDbContext context) : base(context)
    {
    }
}