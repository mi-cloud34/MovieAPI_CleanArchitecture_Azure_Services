
using Core.Persistence.Dynamic;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Application.Featues.Series.Queries.GetListSerie;
using MovieAPI.Application.Featues.Tags.Commands.CreateTag;
using MovieAPI.Application.Featues.Tags.Dtos;
using MovieAPI.Application.Featues.Tags.Models;
using MovieAPI.Application.Featues.Tags.Queries.GetByIdTag;
using MovieAPI.Application.Featues.Tags.Queries.GetListTag;

namespace MovieAPI.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TagController : BaseController
{
    [HttpGet("{Id}")]
    public async Task<IActionResult> GetById([FromRoute] GetByIdTagQuery getByIdTagQuery)
    {
        TagDto result = await Mediator.Send(getByIdTagQuery);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] GetListTagQuery getListTagQuery)
    {
     
        TagListModel result = await Mediator.Send(getListTagQuery);
        return Ok(result);
    }

 

    [HttpPost]
    public async Task<IActionResult> Add([FromForm] CreateTagCommand createTagCommand)
    {
        
        CreatedTagDto result = await Mediator.Send(createTagCommand);
        return Created("", result);
    }

   

   

    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] DeleteTagCommand deleteTagCommand)
    {
        DeletedTagDto result = await Mediator.Send(deleteTagCommand);
        return Ok(result);
    }
}