
using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Reviews.Dtos;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Reviews.Queries.GetByIdReview;

public class GetByIdReviewQuery : IRequest<ReviewDto>
{
    public int Id { get; set; }

    public class GetByIdReviewQueryHandler : IRequestHandler<GetByIdReviewQuery, ReviewDto>
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IMapper _mapper;
       
        public GetByIdReviewQueryHandler(IReviewRepository reviewRepository, IMapper mapper
                                      )
        {
            _reviewRepository = reviewRepository;
            _mapper = mapper;
           
        }


        public async Task<ReviewDto> Handle(GetByIdReviewQuery request, CancellationToken cancellationToken)
        {

            Review? review = await _reviewRepository.GetAsync(b => b.Id == request.Id);
            ReviewDto reviewDto = _mapper.Map<ReviewDto>(review);
            return reviewDto;
        }
    }
}