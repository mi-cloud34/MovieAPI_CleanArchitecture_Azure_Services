using Core.Persistence.Repositories;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Persistence.Context;

namespace MovieAPI.Persistence.Repositories;

public class ReviewRepository : EfRepositoryBase<Review, BaseDbContext>, IReviewRepository
{
    public ReviewRepository(BaseDbContext context) : base(context)
    {
    }
}