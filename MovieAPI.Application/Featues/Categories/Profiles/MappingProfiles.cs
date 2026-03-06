using AutoMapper;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Categories.Dtos;
using MovieAPI.Application.Featues.Categories.Models;

namespace MovieAPI.Application.Featues.Categories.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
      
        CreateMap<Category, DeleteCategoryCommand>().ReverseMap();
        CreateMap<Category, DeleteCategoryDto>().ReverseMap();
        CreateMap<Category, CategoryDto>().ReverseMap();
        CreateMap<Category, CategoryListDto>().ForMember(dest => dest.MovieNames,
        opt => opt.MapFrom(src => src.Movies.Select(m => m.Title))).ForMember(dest => dest.SerieNames,
        opt => opt.MapFrom(src => src.Serieses.Select(s => s.Title))); ;
        CreateMap<Category, CategoryListModel>();
    }
}