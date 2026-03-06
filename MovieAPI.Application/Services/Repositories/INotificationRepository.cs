using Core.Persistence.Repositories;
using MovieApi.Domain.Entities;

namespace MovieAPI.Application.Services.Repositories;

public interface INotificationRepository : IAsyncRepository<Notification>, IRepository<Notification>
{
}