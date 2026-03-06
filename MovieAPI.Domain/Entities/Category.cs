using System;
using Core.Persistence.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApi.Domain.Entities
{
    public class Category:Entity
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public bool Status { get; set; }
        public string? Description { get; set; }
        public virtual ICollection<Movie> Movies { get; set; }
        public virtual ICollection<Serie> Serieses { get; set; }
        public Category()
        {
            Movies = new HashSet<Movie>();
            Serieses = new HashSet<Serie>();

        }
        public Category(int categoryId, string categoryName, bool status, string? description)
        {
            CategoryId = categoryId;
            CategoryName = categoryName;
            Status = status;
            Description = description;
            
        }
    }
}