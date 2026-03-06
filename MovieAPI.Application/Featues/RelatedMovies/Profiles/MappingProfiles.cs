using AutoMapper;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.RelatedMovies.Commands.CreateRelatedMovie;
using MovieAPI.Application.Featues.RelatedMovies.Dtos;
using MovieAPI.Application.Featues.RelatedMovies.Models;

namespace MovieAPI.Application.Featues.RelatedMovies.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<RelatedMovie, CreateRelatedMovieCommand>().ReverseMap();
        CreateMap<RelatedMovie, CreatedRelatedMovieDto>().ReverseMap();
        CreateMap<RelatedMovie, DeleteRelatedMovieCommand>().ReverseMap();
        CreateMap<RelatedMovie, DeletedRelatedMovieDto>().ReverseMap();
        CreateMap<RelatedMovie, RelatedMovieDto>().ReverseMap();
       
        CreateMap<RelatedMovie, RelatedMovieListModel>();
    }
}