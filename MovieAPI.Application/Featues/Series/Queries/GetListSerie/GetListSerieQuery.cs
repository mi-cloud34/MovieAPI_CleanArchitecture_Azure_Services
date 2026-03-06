using AutoMapper;

using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Series.Models;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Series.Queries.GetListSerie;

public class GetListSerieQuery : IRequest<SerieListModel>
{
    

    public class GetListSerieQueryHandler : IRequestHandler<GetListSerieQuery, SerieListModel>
    {
        private readonly ISerieRepository _serieRepository;
        private readonly IMapper _mapper;

        public GetListSerieQueryHandler(ISerieRepository serieRepository, IMapper mapper)
        {
            _serieRepository = serieRepository;
            _mapper = mapper;
        }

        public async Task<SerieListModel> Handle(GetListSerieQuery request, CancellationToken cancellationToken)
        {
            List<Serie?> series = (List<Serie?>)await _serieRepository.GetAllAsync();
            SerieListModel mappedSerieListModel = _mapper.Map<SerieListModel>(series);
            return mappedSerieListModel;
        }
    }
}