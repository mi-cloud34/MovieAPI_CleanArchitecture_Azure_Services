
using AutoMapper;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Movies.Commands.CreateMovie;
using MovieAPI.Application.Featues.Movies.Commands.UpdateMovieCommand;
using MovieAPI.Application.Featues.Movies.Dtos;
using MovieAPI.Application.Featues.Movies.Models;

namespace MovieAPI.Application.Featues.Movies.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Movie, CreateMovieCommand>().ReverseMap();
        CreateMap<Movie, DeleteMovieCommand>().ReverseMap();
        CreateMap<Movie, UpdateMovieCommand>().ReverseMap();
        CreateMap<Movie, DeletedMovieDto>().ReverseMap();
        CreateMap<Movie, MovieDto>().ReverseMap();
        CreateMap<Movie, MovieListDto>().ForMember(dest => dest.UserFullName,
        opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName));
        CreateMap<Movie, MovieListModel>();
    }
}