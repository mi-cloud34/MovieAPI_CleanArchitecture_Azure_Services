using AutoMapper;
using Core.Application.Pipelines.Authorization;
using Core.Application.Pipelines.Caching;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Movies.Dtos;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Movies.Commands.UpdateMovieCommand;

public class UpdateMovieCommand : IRequest<UpdateMovieDto>
{
    public int MovieId { get; set; }
    public string Title { get; set; }
    public List<string> MovieImages { get; set; }
    public decimal Rating { get; set; }
    public string Description { get; set; }
    public int Duration { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string CreatedYear { get; set; }
    public string Status { get; set; }
    public int CategoryId { get; set; }

    public class UpdateMovieCommandHandler : IRequestHandler<UpdateMovieCommand, UpdateMovieDto>
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IMapper _mapper;
       
        public UpdateMovieCommandHandler(IMovieRepository movieRepository, IMapper mapper
                                        )
        {
            _movieRepository = movieRepository;
            _mapper = mapper;
           
        }

        public async Task<UpdateMovieDto> Handle(UpdateMovieCommand request, CancellationToken cancellationToken)
        {
           
            Movie mappedMovie = _mapper.Map<Movie>(request);
            Movie updatedMovie = await _movieRepository.UpdateAsync(mappedMovie);
            UpdateMovieDto updatedMovieDto = _mapper.Map<UpdateMovieDto>(updatedMovie);
            return updatedMovieDto;
        }
    }
}