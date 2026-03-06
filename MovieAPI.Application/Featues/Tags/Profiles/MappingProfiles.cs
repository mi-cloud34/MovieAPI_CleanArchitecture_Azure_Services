using AutoMapper;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Tags.Commands.CreateTag;
using MovieAPI.Application.Featues.Tags.Dtos;
using MovieAPI.Application.Featues.Tags.Models;


namespace MovieAPI.Application.Featues.Tags.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Tag, CreateTagCommand>().ReverseMap();
        CreateMap<Tag, CreatedTagDto>().ReverseMap();
        CreateMap<Tag, DeleteTagCommand>().ReverseMap();
        CreateMap<Tag, DeletedTagDto>().ReverseMap();
        CreateMap<Tag, TagDto>().ReverseMap();
        
        CreateMap<Tag, TagListModel>();
    }
}