using Core.Persistence.Repositories;
using MovieApi.Domain.Entities;

namespace MovieAPI.Application.Services.Repositories;

public interface IRelatedMovieRepository : IAsyncRepository<RelatedMovie>, IRepository<RelatedMovie>
{
}