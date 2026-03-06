
using MovieAPI.Application.Featues.Tags.Dtos;

namespace MovieAPI.Application.Featues.Tags.Models;

public class TagListModel
{
    public IList<TagListDto> Items { get; set; }
}