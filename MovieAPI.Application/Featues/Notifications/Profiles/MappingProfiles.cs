using AutoMapper;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Casts.Commands.CreateCast;
using MovieAPI.Application.Featues.Casts.Dtos;
using MovieAPI.Application.Featues.Notifications.Dtos;
using MovieAPI.Application.Featues.Notifications.Models;


namespace MovieAPI.Application.Featues.Notifications.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
       
        CreateMap<Notification, CreatedNotificationDto>().ReverseMap();
    
        CreateMap<Notification, NotificationDto>().ReverseMap();
        CreateMap<Notification, NotificationListDto>().ForMember(c=>c.UserName,opt=>opt.MapFrom(c=>c.User));
           
        CreateMap<Notification, NotificationListModel>();
    }
}