using Core.Application.Requests;
using Core.Persistence.Dynamic;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Application.Featues.Movies.Commands.CreateMovie;
using MovieAPI.Application.Featues.Movies.Commands.UpdateMovieCommand;
using MovieAPI.Application.Featues.Movies.Dtos;
using MovieAPI.Application.Featues.Movies.Models;
using MovieAPI.Application.Featues.Movies.Queries.GetByIdMovie;
using MovieAPI.Application.Featues.Movies.Queries.GetListMovie;

namespace MovieAPI.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MovieController : BaseController
{
    [HttpGet("{Id}")]
    public async Task<IActionResult> GetById([FromRoute] GetByIdMovieQuery getByIdMovieQuery)
    {
        MovieDto result = await Mediator.Send(getByIdMovieQuery);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] PageRequest pageRequest)
    {
        GetListMovieQuery getListMovieQuery = new()
        { PageRequest = pageRequest };
        MovieListModel result = await Mediator.Send(getListMovieQuery);
        return Ok(result);
    }



    [HttpPost]
    public async Task<IActionResult> Add([FromForm] CreateMovieCommand createMovieCommand)
    {
        createMovieCommand.Files = (IFormFile?)Request.Form.Files;
        CreatedMovieDto result = await Mediator.Send(createMovieCommand);
        return Created("", result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateMovieCommand updateMovieCommand)
    {
        UpdateMovieDto result = await Mediator.Send(updateMovieCommand);
        return Ok(result);
    }

  

    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] DeleteMovieCommand deleteMovieCommand)
    {
        DeletedMovieDto result = await Mediator.Send(deleteMovieCommand);
        return Ok(result);
    }
}