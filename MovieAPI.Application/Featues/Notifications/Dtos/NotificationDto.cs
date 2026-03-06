
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Application.Featues.Notifications.Dtos
{
    public class NotificationDto
    {
        public int NotificationId { get; set; }
        public string MovieName { get; set; }
        public string Subject { get; set; } = null!;

        public string Content { get; set; } = null!;

        public bool IsActive { get; set; }

       

    }
}
