using AutoMapper;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Series.Commands.CreateSerie;
using MovieAPI.Application.Featues.Series.Dtos;
using MovieAPI.Application.Featues.Series.Models;


namespace MovieAPI.Application.Featues.Series.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Serie, CreateSerieCommand>().ReverseMap();
        CreateMap<Serie, CreatedSerieDto>().ReverseMap();
        CreateMap<Serie, DeleteSerieCommand>().ReverseMap();
        CreateMap<Serie, DeletedSerieDto>().ReverseMap();
        CreateMap<Serie, SerieDto>().ReverseMap();
        CreateMap<Serie, Serie>();
            //.ForMember(c => c.SenderName, opt => opt.MapFrom(c => c.User.FirstName))
            //.ForMember(c => c.ReceiveName, opt => opt.MapFrom(c => c.User.FirstName));
        CreateMap<Serie, SerieListModel>();
    }
}