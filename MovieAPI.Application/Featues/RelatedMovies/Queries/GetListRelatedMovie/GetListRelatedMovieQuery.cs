using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.RelatedMovies.Models;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.RelatedMovies.Queries.GetListRelatedMovie;

public class GetListRelatedMovieQuery : IRequest<RelatedMovieListModel>
{

    public class GetListRelatedMovieQueryHandler : IRequestHandler<GetListRelatedMovieQuery, RelatedMovieListModel>
    {
        private readonly IRelatedMovieRepository _relatedMovieRepository;
        private readonly IMapper _mapper;

        public GetListRelatedMovieQueryHandler(IRelatedMovieRepository relatedMovieRepository, IMapper mapper)
        {
            _relatedMovieRepository = relatedMovieRepository;
            _mapper = mapper;
        }

        public async Task<RelatedMovieListModel> Handle(GetListRelatedMovieQuery request, CancellationToken cancellationToken)
        {
            List<RelatedMovie?> relatedMovies = (List<RelatedMovie?>)await _relatedMovieRepository.GetAllAsync();
            RelatedMovieListModel mappedRelatedMovieListModel = _mapper.Map<RelatedMovieListModel>(relatedMovies);
            return mappedRelatedMovieListModel;
        }
    }
}