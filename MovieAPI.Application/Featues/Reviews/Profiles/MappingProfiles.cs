using AutoMapper;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Reviews.Commands.CreateReview;
using MovieAPI.Application.Featues.Reviews.Dtos;
using MovieAPI.Application.Featues.Reviews.Models;


namespace MovieAPI.Application.Featues.Reviews.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Review, CreateReviewCommand>().ReverseMap();
        CreateMap<Review, CreatedReviewDto>().ReverseMap();
        CreateMap<Review, DeleteReviewCommand>().ReverseMap();
        CreateMap<Review, DeletedReviewDto>().ReverseMap();
        CreateMap<Review, ReviewDto>().ReverseMap();
       CreateMap<Review,   ReviewListDto>().ForMember(c => c.UserName, opt => opt.MapFrom(c => c.User.FirstName));
        CreateMap<Review, ReviewListModel>();
    }
}