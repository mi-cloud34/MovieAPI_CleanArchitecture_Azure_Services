using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.RelatedMovies.Dtos;
using MovieAPI.Application.Featues.Reviews.Dtos;
using MovieAPI.Application.Services.Repositories;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.RelatedMovies.Commands.CreateRelatedMovie
{
    public class CreateRelatedMovieCommand : IRequest<List<CreatedRelatedMovieDto>>
    {
        public int MovieId { get; set; }

        public class CreateRelatedMovieCommandHandler : IRequestHandler<CreateRelatedMovieCommand, List<CreatedRelatedMovieDto>>
        {
            IRelatedMovieRepository _relatedMovieRepository;
            private readonly IMapper _mapper;
            private readonly DbContext _baseDbContext;
            private readonly IMovieRepository _movieRepository;
            private readonly IMovieSimilarityService _similarityService;

            public CreateRelatedMovieCommandHandler(IRelatedMovieRepository relatedMovieRepository, IMapper mapper, DbContext dbContext, IMovieRepository movieRepository, IMovieSimilarityService movieSimilarityService)
            {
                _relatedMovieRepository = relatedMovieRepository;
                _mapper = mapper;
                _baseDbContext = dbContext;
                _movieRepository = movieRepository;
                _similarityService = movieSimilarityService;
            }

            public async Task<List<CreatedRelatedMovieDto>> Handle(CreateRelatedMovieCommand request, CancellationToken cancellationToken)
            {
                Movie selectedMovie = await _movieRepository.GetAsync(
                    m => m.Id == request.MovieId);

                List<Movie> allMovies = (await _movieRepository.GetAllAsync()).ToList();

                var similarMovies = _similarityService
                    .GetSimilarMovies(selectedMovie, allMovies, 10);

                var resultDtos = new List<CreatedRelatedMovieDto>();

                foreach (var movie in similarMovies)
                {
                    var relatedMovie = new RelatedMovie
                    {
                        MovieId = selectedMovie.Id,
                        RelatedMovieId = movie.Id,
                        SimilarityScore = 4.0f
                    };

                    RelatedMovie created =
                        await _relatedMovieRepository.AddAsync(relatedMovie);

                    CreatedRelatedMovieDto dto =
                        _mapper.Map<CreatedRelatedMovieDto>(created);

                    resultDtos.Add(dto);
                }

                return resultDtos;
            }
        }
    }
}
