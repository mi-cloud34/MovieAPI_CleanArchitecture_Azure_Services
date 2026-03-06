
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Application.Featues.Users.Commands.CreateUser;
using MovieAPI.Application.Featues.Users.Commands.DeleteUser;
using MovieAPI.Application.Featues.Users.Commands.UpdateUser;
using MovieAPI.Application.Featues.Users.Commands.UpdateUserFromAuth;
using MovieAPI.Application.Featues.Users.Dtos;
using MovieAPI.Application.Featues.Users.Models;
using MovieAPI.Application.Featues.Users.Queries.GetByIdUser;
using MovieAPI.Application.Featues.Users.Queries.GetListUser;

namespace MovieAPI.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : BaseController
{
    [HttpGet("{Id}")]
    public async Task<IActionResult> GetById([FromRoute] GetByIdUserQuery getByIdUserQuery)
    {
        UserDto result = await Mediator.Send(getByIdUserQuery);
        return Ok(result);
    }

    [HttpGet("GetFromAuth")]
    public async Task<IActionResult> GetFromAuth()
    {
        GetByIdUserQuery getByIdUserQuery = new() { Id = getUserIdFromRequest() };
        UserDto result = await Mediator.Send(getByIdUserQuery);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] GetListUserQuery getListUserQuery)
    {
      
        UserListModel result = await Mediator.Send(getListUserQuery);
        return Ok(result);
    }


    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateUserCommand updateUserCommand)
    {
        UpdatedUserDto result = await Mediator.Send(updateUserCommand);
        return Ok(result);
    }

    [HttpPut("FromAuth")]
    public async Task<IActionResult> UpdateFromAuth([FromBody] UpdateUserFromAuthCommand updateUserFromAuthCommand)
    {
        updateUserFromAuthCommand.Id = getUserIdFromRequest();
        UpdatedUserFromAuthDto result = await Mediator.Send(updateUserFromAuthCommand);
        return Ok(result);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] DeleteUserCommand deleteUserCommand)
    {
        DeletedUserDto result = await Mediator.Send(deleteUserCommand);
        return Ok(result);
    }
}