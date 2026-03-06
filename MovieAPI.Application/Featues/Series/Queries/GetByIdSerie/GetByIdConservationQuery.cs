using AutoMapper;

using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Series.Dtos;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Series.Queries.GetByIdSerie;

public class GetByIdSerieQuery : IRequest<SerieDto>
{
    public int Id { get; set; }

    public class GetByIdSerieQueryHandler : IRequestHandler<GetByIdSerieQuery, SerieDto>
    {
        private readonly ISerieRepository _serieRepository;
        private readonly IMapper _mapper;
       
        public GetByIdSerieQueryHandler(ISerieRepository serieRepository, IMapper mapper
                                      )
        {
            _serieRepository =serieRepository;
            _mapper = mapper;
           
        }


        public async Task<SerieDto> Handle(GetByIdSerieQuery request, CancellationToken cancellationToken)
        {

            Serie? serie = await _serieRepository.GetAsync(b => b.Id == request.Id);
            SerieDto serieDto = _mapper.Map<SerieDto>(serie);
            return serieDto;
        }
    }
}