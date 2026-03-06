using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Notifications.Dtos
{
    public class CreatedNotificationDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
    }
}
