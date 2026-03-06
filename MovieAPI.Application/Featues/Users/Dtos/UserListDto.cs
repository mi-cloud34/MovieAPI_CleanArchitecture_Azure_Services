using Core.Security.Entities;

namespace MovieAPI.Application.Featues.Users.Dtos;

public class UserListDto
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public bool Status { get; set; }
    public ICollection<User> Followers { get; set; }
    public ICollection<User> Following { get; set; }
}