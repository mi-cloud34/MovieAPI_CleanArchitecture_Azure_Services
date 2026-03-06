using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Persistence.Repositories;
namespace MovieApi.Domain.Entities
{
    public class Tag:Entity

    {
        public int TagId { get; set; }
        public string Title { get; set; }
        public Tag()
        {
            
        }
        public Tag(int tagId,string title)
        {
            TagId= tagId;
            Title= title;
        }
    }
}