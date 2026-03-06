using MovieAPI.Application.Featues.RelatedMovies.Dtos;

namespace MovieAPI.Application.Featues.RelatedMovies.Models;

public class RelatedMovieListModel
{
    public IList<RelatedMovieListDto> Items { get; set; }
}