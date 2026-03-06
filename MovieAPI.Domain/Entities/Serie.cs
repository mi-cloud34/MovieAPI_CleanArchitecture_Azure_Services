using System;
using System.Collections.Generic;
using Core.Persistence.Repositories;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApi.Domain.Entities
{
    public class Serie:Entity
    {
        public int SeriesId { get; set; }
        public string Title { get; set; }
        public string CoverImageUrl { get; set; }
        public decimal Rating { get; set; }
        public string Description { get; set; }
        public DateTime FirstAirDate { get; set; }
        public int CreatedYear { get; set; }
        public int? AverageEpisodeDuration { get; set; }
        public int SeasonCount { get; set; }
        public int EpisodeCount { get; set; }
        public string Status { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public Serie()
        {
            
        }
        public Serie(int seriesId, string title, string coverImageUrl, decimal rating, string description, DateTime firstAirDate, int createdYear, int? averageEpisodeDuration, int seasonCount, int episodeCount, string status, int categoryId, Category category)
        {
            SeriesId = seriesId;
            Title = title;
            CoverImageUrl = coverImageUrl;
            Rating = rating;
            Description = description;
            FirstAirDate = firstAirDate;
            CreatedYear = createdYear;
            AverageEpisodeDuration = averageEpisodeDuration;
            SeasonCount = seasonCount;
            EpisodeCount = episodeCount;
            Status = status;
            CategoryId = categoryId;
            Category = category;
        }
    }
}