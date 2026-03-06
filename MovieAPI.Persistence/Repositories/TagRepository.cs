using Core.Persistence.Repositories;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Persistence.Context;

namespace MovieAPI.Persistence.Repositories;

public class TagRepository : EfRepositoryBase<Tag, BaseDbContext>, ITagRepository
{
    public TagRepository(BaseDbContext context) : base(context)
    {
    }
}