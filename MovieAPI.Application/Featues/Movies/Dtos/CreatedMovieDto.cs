using Core.Security.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Movies.Dtos
{
    public class CreatedMovieDto
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public decimal Rating { get; set; }
        public string MovieName { get; set; }
        public User User { get; set; }
    }
}
