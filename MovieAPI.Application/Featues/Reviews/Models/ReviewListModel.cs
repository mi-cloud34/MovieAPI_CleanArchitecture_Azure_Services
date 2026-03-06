using MovieAPI.Application.Featues.Reviews.Dtos;

namespace MovieAPI.Application.Featues.Reviews.Models;

public class ReviewListModel
{
    public IList<ReviewListDto> Items { get; set; }
}