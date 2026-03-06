using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Movies.Dtos;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Movies.Queries.GetByIdMovie;

public class GetByIdMovieQuery : IRequest<MovieDto>
{
    public int Id { get; set; }

    public class GetByIdMovieQueryHandler : IRequestHandler<GetByIdMovieQuery, MovieDto>
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IMapper _mapper;
       
        public GetByIdMovieQueryHandler(IMovieRepository movieRepository, IMapper mapper
                                      )
        {
            _movieRepository = movieRepository;
            _mapper = mapper;
           
        }


        public async Task<MovieDto> Handle(GetByIdMovieQuery request, CancellationToken cancellationToken)
        {
          
            Movie? movie = await _movieRepository.GetAsync(b => b.Id == request.Id);
            MovieDto movieDto = _mapper.Map<MovieDto>(movie);
            return movieDto;
        }
    }
}