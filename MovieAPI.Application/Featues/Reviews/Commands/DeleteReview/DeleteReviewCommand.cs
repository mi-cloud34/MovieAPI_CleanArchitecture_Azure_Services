
using AutoMapper;
using Core.Application.Pipelines.Authorization;

using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Reviews.Dtos;
using MovieAPI.Application.Services.Repositories;

public class DeleteReviewCommand : IRequest<DeletedReviewDto>
{
   


    public class DeleteReviewCommandHandler : IRequestHandler<DeleteReviewCommand, DeletedReviewDto>
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IMapper _mapper;
      
        public DeleteReviewCommandHandler(IReviewRepository reviewRepository, IMapper mapper)
                                       
        {
            _reviewRepository = reviewRepository;
            _mapper = mapper;
           
        }

        public async Task<DeletedReviewDto> Handle(DeleteReviewCommand request, CancellationToken cancellationToken)
        {

            Review mappedReview = _mapper.Map<Review>(request);
            Review deletedReview = await _reviewRepository.DeleteAsync(mappedReview);
            DeletedReviewDto deletedReviewDto = _mapper.Map<DeletedReviewDto>(deletedReview);
            return deletedReviewDto;
        }
    }
}