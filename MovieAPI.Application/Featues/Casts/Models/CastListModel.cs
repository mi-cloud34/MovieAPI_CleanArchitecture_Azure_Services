using MovieAPI.Application.Featues.Casts.Dtos;

namespace MovieAPI.Application.Featues.Casts.Models;

public class CastListModel
{
    public IList<CastListDto> Items { get; set; }
}