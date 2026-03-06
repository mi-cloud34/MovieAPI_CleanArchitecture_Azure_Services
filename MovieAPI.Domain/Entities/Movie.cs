using System;
using System.Collections.Generic;
using Core.Persistence.Repositories;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MovieAPI.Domain.Entities;
using Core.Security.Entities;

namespace MovieApi.Domain.Entities
{
    public class Movie:Entity
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public List<MovieImages> MovieImages { get; set; }
        public decimal Rating { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string CreatedYear { get; set; }
        public string Status { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public User User { get; set; }
        public virtual List<Review> Reviews { get; set; }

        public Movie()
        {
            
        }
        public Movie(int movieId, string title, List<MovieImages> movieImages, decimal rating, string description, int duration, DateTime releaseDate, string createdYear, string status, int categoryId, Category category, List<Review> reviews ,User user  )
        {
            MovieId = movieId;
            Title = title;
            MovieImages = movieImages;
            Rating = rating;
            Description = description;
            Duration = duration;
            ReleaseDate = releaseDate;
            CreatedYear = createdYear;
            Status = status;
            CategoryId = categoryId;
            Category = category;
            User = user;
            Reviews = reviews;
        }
    }
}