using AutoMapper;
using Core.Security.Entities;
using MovieAPI.Application.Featues.Auths.Dtos;

namespace MovieAPI.Application.Featues.Auths.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<RefreshToken, RevokedTokenDto>().ReverseMap();
    }
}