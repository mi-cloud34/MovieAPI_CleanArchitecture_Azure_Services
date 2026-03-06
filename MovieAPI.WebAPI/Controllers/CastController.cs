
using Core.Persistence.Dynamic;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Application.Featues.Casts.Commands.CreateCast;
using MovieAPI.Application.Featues.Casts.Commands.UpdateCast;
using MovieAPI.Application.Featues.Casts.Dtos;
using MovieAPI.Application.Featues.Casts.Models;
using MovieAPI.Application.Featues.Casts.Queries.GetByIdCast;
using MovieAPI.Application.Featues.Casts.Queries.GetListCast;

namespace MovieAPI.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CastController : BaseController
{
    [HttpGet("{Id}")]
    public async Task<IActionResult> GetById([FromRoute] GetByIdCastQuery getByIdCastQuery)
    {
        CastDto result = await Mediator.Send(getByIdCastQuery);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] GetListCastQuery getListCastQuery)
    {
       
       
        CastListModel result = await Mediator.Send(getListCastQuery);
        return Ok(result);
    }

  

    [HttpPost]
    public async Task<IActionResult> Add([FromForm] CreateCastCommand createCastCommand)
    {
       
        CreatedCastDto result = await Mediator.Send(createCastCommand);
        return Created("", result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateCastCommand updateCastCommand)
    {
        UpdatedCastDto result = await Mediator.Send(updateCastCommand);
        return Ok(result);
    }

 

    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] DeleteCastCommand deleteCastCommand)
    {
        DeletedCastDto result = await Mediator.Send(deleteCastCommand);
        return Ok(result);
    }
}