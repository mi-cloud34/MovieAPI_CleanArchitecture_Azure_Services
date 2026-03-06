using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Persistence.Repositories;

namespace MovieApi.Domain.Entities
{
    public class RelatedMovie:Entity
    {
        public int RelatedMovieId { get; set; }
        public int MovieId { get; set; }
        public int UserId { get; set; }
        public bool IsWatch { get; set; }
        public double SimilarityScore { get; set; }
        public RelatedMovie()
        {
            
        }
        public RelatedMovie(   int relatedMovieId, int movieId, int userId, bool ısWatch,double  smilarScore    )
        {
            RelatedMovieId = relatedMovieId;
            MovieId = movieId;
            UserId = userId;
            IsWatch = ısWatch;
            SimilarityScore = smilarScore;
        }
    }
}