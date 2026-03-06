using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.RelatedMovies.Dtos;
using MovieAPI.Application.Featues.Reviews.Dtos;
using MovieAPI.Application.Services.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Reviews.Commands.UpdateReview
{
    public class UpdateReviewCommand : IRequest<UpdateReviewDto>
    {
        public string ReviewComment { get; set; }
        public byte UserRating { get; set; }
        public int MovieId { get; set; }
        public bool IsSpoiler { get; set; }
        public class UpdateReviewCommandHandler : IRequestHandler<UpdateReviewCommand, UpdateReviewDto>
        {
            private readonly IReviewRepository _reviewRepository;
            private readonly IMapper _mapper;
            public UpdateReviewCommandHandler(IReviewRepository reviewRepository, IMapper mapper)
            {
                _reviewRepository = reviewRepository;
                _mapper = mapper;
            }

            public async Task<UpdateReviewDto> Handle(UpdateReviewCommand request, CancellationToken cancellationToken)
            {
                Review mappedReview = _mapper.Map<Review>(request);
                await _reviewRepository.UpdateAsync(mappedReview);
                UpdateReviewDto updatedReviewDto = _mapper.Map<UpdateReviewDto>(mappedReview);
                return updatedReviewDto;
            }
        }
    }
}
