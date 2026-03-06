using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Casts.Dtos
{
    public class CreatedCastDto
    {
        public int CastId { get; set; }
        public string FullName { get; set; } // Name + Surname
        public string Title { get; set; }
        public string ImageUrl { get; set; }
    }
}
