
using Core.Application.Requests;
using Core.Persistence.Dynamic;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Application.Featues.RelatedMovies.Commands.CreateRelatedMovie;
using MovieAPI.Application.Featues.RelatedMovies.Commands.UpdateRelatedMovie;
using MovieAPI.Application.Featues.RelatedMovies.Dtos;
using MovieAPI.Application.Featues.RelatedMovies.Models;
using MovieAPI.Application.Featues.RelatedMovies.Queries.GetByIdRelatedMovie;
using MovieAPI.Application.Featues.RelatedMovies.Queries.GetListRelatedMovie;

namespace MovieAPI.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RelatedMovieController : BaseController
{
    [HttpGet("{Id}")]
    public async Task<IActionResult> GetById([FromRoute] GetByIdRelatedMovieQuery getByIdRelatedMovieQuery)
    {
        RelatedMovieDto result = await Mediator.Send(getByIdRelatedMovieQuery);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery]GetListRelatedMovieQuery listRelatedMovieQuery)
    {
     
        RelatedMovieListModel result = await Mediator.Send(listRelatedMovieQuery);
        return Ok(result);
    }



    [HttpPost]
    public async Task<IActionResult> Add([FromForm] CreateRelatedMovieCommand createRelatedMovieCommand)
    {
       
        List<CreatedRelatedMovieDto> result = await Mediator.Send(createRelatedMovieCommand);
        return Created("", result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateRelatedMovieCommand updateRelateMovieCommand)
    {
        UpdatedRelatedMovieDto result = await Mediator.Send(updateRelateMovieCommand);
        return Ok(result);
    }


    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] DeleteRelatedMovieCommand deleteRelatedMovieCommand)
    {
        DeletedRelatedMovieDto result = await Mediator.Send(deleteRelatedMovieCommand);
        return Ok(result);
    }
}