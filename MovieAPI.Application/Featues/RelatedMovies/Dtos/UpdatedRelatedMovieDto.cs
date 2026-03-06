using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.RelatedMovies.Dtos
{
    public class UpdatedRelatedMovieDto
    {
        public int RelatedMovieId { get; set; }
        public int MovieId { get; set; }
        public int UserId { get; set; }
        public bool IsWatch { get; set; }
        public double SimilarityScore { get; set; }
    }
}
