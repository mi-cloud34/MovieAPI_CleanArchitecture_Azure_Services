using Core.Persistence.Repositories;
using Core.Security.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Auths.Dtos.EventAuthBus
{
    public class DeleteEventUser : User
    {
        public DateTime CreatedAt { get; set; }
    }
}
