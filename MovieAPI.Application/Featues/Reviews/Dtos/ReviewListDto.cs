using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Reviews.Dtos
{
    public class ReviewListDto
    {
        public int ReviewId { get; set; }
        public byte UserRating { get; set; }
        public string ReviewComment { get; set; }
        public DateTime ReviewDate { get; set; }

        public string UserName { get; set; }
    }
}
