using Core.Persistence.Repositories;
using Core.Security.Entities;

namespace MovieAPI.Application.Services.Repositories;

public interface IOtpAuthenticatorRepository : IAsyncRepository<OtpAuthenticator>, IRepository<OtpAuthenticator>
{
}