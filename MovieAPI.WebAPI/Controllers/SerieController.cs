
using Core.Application.Requests;
using Core.Persistence.Dynamic;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Application.Featues.Series.Commands.CreateSerie;
using MovieAPI.Application.Featues.Series.Commands.UpdateSerie;
using MovieAPI.Application.Featues.Series.Dtos;
using MovieAPI.Application.Featues.Series.Models;
using MovieAPI.Application.Featues.Series.Queries.GetByIdSerie;
using MovieAPI.Application.Featues.Series.Queries.GetListSerie;

namespace MovieAPI.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SerieController : BaseController
{
    [HttpGet("{Id}")]
    public async Task<IActionResult> GetById([FromRoute] GetByIdSerieQuery getByIdSerieQuery)
    {
        SerieDto result = await Mediator.Send(getByIdSerieQuery);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] GetListSerieQuery getListSerieQuery)
    {
      
        SerieListModel result = await Mediator.Send(getListSerieQuery);
        return Ok(result);
    }

  
    [HttpPost]
    public async Task<IActionResult> Add([FromForm] CreateSerieCommand createSerieCommand)
    {
       
        CreatedSerieDto result = await Mediator.Send(createSerieCommand);
        return Created("", result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateSerieCommand updateSerieCommand)
    {
        UpdatedSerieDto result = await Mediator.Send(updateSerieCommand);
        return Ok(result);
    }

 

    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] DeleteSerieCommand deleteSerieCommand)
    {
        DeletedSerieDto result = await Mediator.Send(deleteSerieCommand);
        return Ok(result);
    }
}