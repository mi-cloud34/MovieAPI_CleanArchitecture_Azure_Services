using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Reviews.Dtos
{
    public  class UpdateReviewDto
    {
        public int ReviewId { get; set; }
        public string ReviewComment { get; set; }
        public byte UserRating { get; set; }
        public bool IsSpoiler { get; set; }
        public bool Status { get; set; }
    }
}
