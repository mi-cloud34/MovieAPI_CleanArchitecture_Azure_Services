using MovieAPI.Application.Featues.Series.Dtos;

namespace MovieAPI.Application.Featues.Series.Models;

public class SerieListModel
{
    public IList<SerieListDto> Items { get; set; }
}