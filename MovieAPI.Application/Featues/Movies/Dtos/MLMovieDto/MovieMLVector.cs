using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Movies.Dtos.MLMovieDto
{
 
    public class MovieMLVector
    {
        public int MovieId { get; set; }

        [VectorType]
        public float[] Features { get; set; } = null!;
    }

}
