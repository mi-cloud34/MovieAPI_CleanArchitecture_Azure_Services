using AutoMapper;
using Core.Application.Requests;
using Core.Persistence.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Movies.Models;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Movies.Queries.GetListMovie;

public class GetListMovieQuery : IRequest<MovieListModel>
{
    public PageRequest PageRequest { get; set; }

    public class GetListCarQueryHandler : IRequestHandler<GetListMovieQuery, MovieListModel>
    {
        private readonly IMovieRepository _movieRepository;
        private readonly IMapper _mapper;

        public GetListCarQueryHandler(IMovieRepository movieRepository, IMapper mapper)
        {
            _movieRepository = movieRepository;
            _mapper = mapper;
        }

        public async Task<MovieListModel> Handle(GetListMovieQuery request, CancellationToken cancellationToken)
        {
            IPaginate<Movie> cars = await _movieRepository.GetListAsync(
                                                                    index: request.PageRequest.Page,
                                                                    size: request.PageRequest.PageSize);
            MovieListModel mappedMovieListModel = _mapper.Map<MovieListModel>(cars);
            return mappedMovieListModel;
        }
    }
}