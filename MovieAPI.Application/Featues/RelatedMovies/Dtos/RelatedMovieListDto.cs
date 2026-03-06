using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.RelatedMovies.Dtos
{
    public class RelatedMovieListDto
    {
        public int Id { get; set; }
        public string SenderName { get; set; }
        public string ReceiveName { get; set; }
    }
}
