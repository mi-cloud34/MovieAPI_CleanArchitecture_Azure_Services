
using Core.FileStorage;
using MovieApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Domain.Entities
{
    public class MovieImages : Files
    {
        public string Name { get; set; }
        public int? MovieId { get; set; }
        public virtual Movie Movie { get; set; }
        public string Path { get; set; }
        public MovieImages()
        {

        }

        public MovieImages(int id, string name, int movieId, string path, string storage) : this()
        {
            Id = id;
            Name = name;
            MovieId = movieId;
            Path = path;
            Storage = storage;
        }
    }
}

