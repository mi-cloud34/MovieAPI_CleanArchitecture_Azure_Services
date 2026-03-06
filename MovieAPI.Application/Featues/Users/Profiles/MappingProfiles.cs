
using AutoMapper;
using Core.Security.Entities;
using MovieAPI.Application.Featues.Users.Commands.CreateUser;
using MovieAPI.Application.Featues.Users.Commands.DeleteUser;
using MovieAPI.Application.Featues.Users.Commands.UpdateUser;
using MovieAPI.Application.Featues.Users.Commands.UpdateUserFromAuth;
using MovieAPI.Application.Featues.Users.Dtos;

namespace MovieAPI.Application.Featues.Users.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<User, CreateUserCommand>().ReverseMap();
        CreateMap<User, CreatedUserDto>().ReverseMap();
        CreateMap<User, UpdateUserCommand>().ReverseMap();
        CreateMap<User, UpdatedUserDto>().ReverseMap();
        CreateMap<User, UpdateUserFromAuthCommand>().ReverseMap();
        CreateMap<User, UpdatedUserFromAuthDto>().ReverseMap();
        CreateMap<User, DeleteUserCommand>().ReverseMap();
        CreateMap<User, DeletedUserDto>().ReverseMap();
        CreateMap<User, UserDto>().ReverseMap();
        CreateMap<User, UserListDto>()
           ;
        CreateMap<User, Models.UserListModel>().ReverseMap();
    }
}