using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Persistence.Repositories;
using Core.Security.Entities;

namespace MovieApi.Domain.Entities
{
    public class Review:Entity
    {
        public int ReviewId { get; set; }
        public string ReviewComment { get; set; }
        public byte UserRating { get; set; }
        public DateTime ReviewDate { get; set; }
        public bool Status { get; set; }
        public string UserId { get; set; }
        public int MovieId { get; set; }
        public Movie Movie { get; set; }
        public bool IsSpoiler { get; set; }
        public int LikeCount { get; set; }
        public decimal? SentimentScore { get; set; }
        public User User { get; set; }
        public Review()
        {
            
        }
       public Review(int reviewId, string reviewComment, byte userRating, DateTime reviewDate, bool status, string userId, int movieId, Movie movie, bool ısSpoiler, int likeCount, decimal? sentimentScore,User user )
        {
            ReviewId = reviewId;
            ReviewComment = reviewComment;
            UserRating = userRating;
            ReviewDate = reviewDate;
            Status = status;
            UserId = userId;
            MovieId = movieId;
            Movie = movie;
            IsSpoiler = ısSpoiler;
            LikeCount = likeCount;
            SentimentScore = sentimentScore;
            User = user;
        }
    }
}