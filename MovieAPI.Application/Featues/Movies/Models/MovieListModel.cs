using MovieAPI.Application.Featues.Movies.Dtos;

namespace MovieAPI.Application.Featues.Movies.Models;

public class MovieListModel
{
    public IList<MovieListDto> Items { get; set; }
}