using Core.Security.Entities;
using Core.Security.JWT;

namespace MovieAPI.Application.Featues.Auths.Dtos;

public class RefreshedTokensDto
{
    public AccessToken AccessToken { get; set; }
    public RefreshToken RefreshToken { get; set; }
}