
using Core.Application.Requests;
using Core.Persistence.Dynamic;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using MovieAPI.Application.Featues.Reviews.Commands.CreateReview;
using MovieAPI.Application.Featues.Reviews.Commands.UpdateReview;
using MovieAPI.Application.Featues.Reviews.Dtos;
using MovieAPI.Application.Featues.Reviews.Models;
using MovieAPI.Application.Featues.Reviews.Queries.GetByIdReview;
using MovieAPI.Application.Featues.Reviews.Queries.GetListReview;

namespace MovieAPI.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReviewController : BaseController
{
    [HttpGet("{Id}")]
    public async Task<IActionResult> GetById([FromRoute] GetByIdReviewQuery getByIdReviewQuery)
    {
        ReviewDto result = await Mediator.Send(getByIdReviewQuery);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] GetListReviewQuery getListReviewQuery)
    {
       
        ReviewListModel result = await Mediator.Send(getListReviewQuery);
        return Ok(result);
    }

   

    [HttpPost]
    public async Task<IActionResult> Add([FromForm] CreateReviewCommand createReviewCommand)
    {
       
        CreatedReviewDto result = await Mediator.Send(createReviewCommand);
        return Created("", result);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateReviewCommand updateReviewCommand)
    {
        UpdateReviewDto result = await Mediator.Send(updateReviewCommand);
        return Ok(result);
    }

   
    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] DeleteReviewCommand deleteReviewCommand)
    {
        DeletedReviewDto result = await Mediator.Send(deleteReviewCommand);
        return Ok(result);
    }
}