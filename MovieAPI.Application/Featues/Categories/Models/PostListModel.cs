using MovieAPI.Application.Featues.Categories.Dtos;

namespace MovieAPI.Application.Featues.Categories.Models;

public class CategoryListModel
{
    public IList<CategoryListDto> Items { get; set; }
}