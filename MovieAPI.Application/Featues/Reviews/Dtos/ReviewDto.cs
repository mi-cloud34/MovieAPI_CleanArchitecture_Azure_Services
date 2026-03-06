using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Reviews.Dtos
{
    public class ReviewDto
    {
        public int ReviewId { get; set; }
        public string ReviewComment { get; set; }
        public byte UserRating { get; set; }
        public DateTime ReviewDate { get; set; }
        public bool IsSpoiler { get; set; }
        public int LikeCount { get; set; }
        public decimal? SentimentScore { get; set; }

        public string UserName { get; set; }
        public string MovieTitle { get; set; }


    }
}
