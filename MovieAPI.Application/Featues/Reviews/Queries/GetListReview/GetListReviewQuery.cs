using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Reviews.Models;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Reviews.Queries.GetListReview;

public class GetListReviewQuery : IRequest<ReviewListModel>
{

    public class GetListReviewQueryHandler : IRequestHandler<GetListReviewQuery, ReviewListModel>
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IMapper _mapper;

        public GetListReviewQueryHandler(IReviewRepository reviewRepository, IMapper mapper)
        {
            _reviewRepository = reviewRepository;
            _mapper = mapper;
        }

        public async Task<ReviewListModel> Handle(GetListReviewQuery request, CancellationToken cancellationToken)
        {
            List<Review?> reviews = (List<Review?>)await _reviewRepository.GetAllAsync();
            ReviewListModel mappedReviewListModel = _mapper.Map<ReviewListModel>(reviews);
            return mappedReviewListModel;
        }
    }
}