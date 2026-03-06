
using Core.Persistence.Dynamic;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Application.Featues.Categories.Commands.CreateCategory;
using MovieAPI.Application.Featues.Categories.Commands.UpdateCategory;
using MovieAPI.Application.Featues.Categories.Dtos;
using MovieAPI.Application.Featues.Categories.Models;
using MovieAPI.Application.Featues.Categories.Queries.GetByIdCategory;
using MovieAPI.Application.Featues.Categories.Queries.GetListCategory;

namespace MovieAPI.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController : BaseController
{
    [HttpGet("{Id}")]
    public async Task<IActionResult> GetById([FromRoute] GetByIdCategoryQuery getByIdCategoryQuery)
    {
        CategoryDto result = await Mediator.Send(getByIdCategoryQuery);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] GetListCategoryQuery getListCategoryQuery)
    {
      
        CategoryListModel result = await Mediator.Send(getListCategoryQuery);
        return Ok(result);
    }

 

    [HttpPost]
    public async Task<IActionResult> Add([FromForm] CreateCategoryCommand createCategoryCommand)
    {
      
        CreatedCategoryDto result = await Mediator.Send(createCategoryCommand);
        return Created("", result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateCategoryCommand updateCategoryCommand)
    {
        UpdateCategoryDto result = await Mediator.Send(updateCategoryCommand);
        return Ok(result);
    }


    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] DeleteCategoryCommand deleteCategoryCommand)
    {
        DeleteCategoryDto result = await Mediator.Send(deleteCategoryCommand);
        return Ok(result);
    }
}