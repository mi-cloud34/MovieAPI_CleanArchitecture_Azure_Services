using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Movies.Dtos
{
    public class MovieListDto
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public decimal Rating { get; set; }
        public string CategoryName { get; set; }
        public string UserFullName { get; set; }
    }
}
