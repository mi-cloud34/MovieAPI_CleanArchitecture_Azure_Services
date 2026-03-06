

using MovieAPI.Application.Featues.Users.Dtos;

namespace MovieAPI.Application.Featues.Users.Models;

public class UserListModel 
{
    public IList<UserListDto> Items { get; set; }
}