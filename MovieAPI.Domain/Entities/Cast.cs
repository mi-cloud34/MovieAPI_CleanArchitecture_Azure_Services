using Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApi.Domain.Entities
{
    public class Cast:Entity
    {
        public int CastId { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string ImageUrl { get; set; }
        public string? Overview { get; set; }
        public string? Biography { get; set; }
        public int PhoneNumber { get; set; }
        public Cast()
        {

        }
        public Cast(int castId, string title, string name, string surname, string ımageUrl, string? overview, string? biography)
        {
            CastId = castId;
            Title = title;
            Name = name;
            Surname = surname;
            ImageUrl = ımageUrl;
            Overview = overview;
            Biography = biography;
        }
    }
    
}