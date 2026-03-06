using Core.Persistence.Repositories;
using Core.Security.Entities;
using MovieApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Movies.Dtos.EventNotificationBus
{
    public class CreatedEventNotification:Notification
    {

        public string MovieName { get; set; }
        public string Content { get; set; }
        public string Email { get; set; }
        public User User { get; set; }

    }
}