using System;
using Core.Persistence.Repositories;
using Core.Security.Entities;
using Microsoft.EntityFrameworkCore;

namespace MovieApi.Domain.Entities;

public partial class Notification:Entity
{
   
    public int NotificationId { get; set; }
    public string MovieName { get; set; }
    public string Subject { get; set; } = null!;

    public string Content { get; set; } = null!;

    public bool IsActive { get; set; }

    public User User { get; set; }
    public Notification()
    {
        
    }
    public Notification(int notificationId, string subject,string movieName, string content, DateTime createdOn, DateTime scheduledSendTime, bool ısActive, User user)
    {
        NotificationId = notificationId;
        Subject = subject;
        Content = content;
        MovieName = movieName;
        IsActive = ısActive;
        User = user;
    }
}