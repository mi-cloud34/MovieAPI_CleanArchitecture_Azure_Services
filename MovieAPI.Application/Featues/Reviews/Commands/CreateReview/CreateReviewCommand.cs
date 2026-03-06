using AutoMapper;
using Core.FileStorage;
using MediatR;
using Microsoft.AspNetCore.Http;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Reviews.Dtos;
using MovieAPI.Application.Services.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Reviews.Commands.CreateReview
{
    public class CreateReviewCommand : IRequest<CreatedReviewDto>
    {
        public int ReviewId { get; set; }
        public string ReviewComment { get; set; }
        public byte UserRating { get; set; }
      
       
        public bool IsSpoiler { get; set; }
        public int LikeCount { get; set; }
        public decimal? SentimentScore { get; set; }
        public class CreateReviewCommandHandler : IRequestHandler<CreateReviewCommand, CreatedReviewDto>
        {
           private readonly IReviewRepository _reviewRepository;
            private readonly IMapper _mapper;
          
            public CreateReviewCommandHandler(IReviewRepository reviewRepository, IMapper mapper, IStorageService storageServices)
            {
                _reviewRepository = reviewRepository;
                _mapper = mapper;
               
            }

            public async Task<CreatedReviewDto> Handle(CreateReviewCommand request, CancellationToken cancellationToken)
            {
                Review mappedReview = _mapper.Map<Review>(request);

                Review createReview = await _reviewRepository.AddAsync(mappedReview);
                CreatedReviewDto createdReviewDto = _mapper.Map<CreatedReviewDto>(mappedReview);
                return createdReviewDto;

            }
        }
    }
}
