using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.RelatedMovies.Dtos;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.RelatedMovies.Queries.GetByIdRelatedMovie;

public class GetByIdRelatedMovieQuery : IRequest<RelatedMovieDto>
{
    public int Id { get; set; }

    public class GetByIdRelatedMovieQueryHandler : IRequestHandler<GetByIdRelatedMovieQuery, RelatedMovieDto>
    {
        private readonly IRelatedMovieRepository _relatedMovieRepository;
        private readonly IMapper _mapper;
       
        public GetByIdRelatedMovieQueryHandler(IRelatedMovieRepository relatedMovieRepository, IMapper mapper
                                      )
        {
            _relatedMovieRepository = relatedMovieRepository;
            _mapper = mapper;
           
        }


        public async Task<RelatedMovieDto> Handle(GetByIdRelatedMovieQuery request, CancellationToken cancellationToken)
        {

            RelatedMovie? relatedMovie = await _relatedMovieRepository.GetAsync(b => b.Id == request.Id);
            RelatedMovieDto relatedMovieDto = _mapper.Map<RelatedMovieDto>(relatedMovie);
            return relatedMovieDto;
        }
    }
}