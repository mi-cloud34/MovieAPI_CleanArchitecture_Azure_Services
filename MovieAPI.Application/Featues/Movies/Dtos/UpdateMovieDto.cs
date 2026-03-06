using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Movies.Dtos
{
    public class UpdateMovieDto
    {
        public int Id { get; set; }
        public string Description { get; set; }

        public int? UserId { get; set; }

        public string PostText { get; set; }
    }
}
