using AutoMapper;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Casts.Commands.CreateCast;
using MovieAPI.Application.Featues.Casts.Dtos;
using MovieAPI.Application.Featues.Casts.Models;


namespace MovieAPI.Application.Featues.Casts.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Cast, CreateCastCommand>().ReverseMap();
        CreateMap<Cast, CreatedCastDto>().ReverseMap();
        CreateMap<Cast, DeleteCastCommand>().ReverseMap();
        CreateMap<Cast, DeletedCastDto>().ReverseMap();
        CreateMap<Cast, CastDto>().ReverseMap();
        CreateMap<Cast, CastListDto>();
            //.ForMember(c => c.SenderName, opt => opt.MapFrom(c => c.User.FirstName))
            //.ForMember(c => c.ReceiveName, opt => opt.MapFrom(c => c.User.FirstName));
        CreateMap<Cast, CastListModel>();
    }
}