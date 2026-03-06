using MovieAPI.Application.Featues.Casts.Dtos;
using MovieAPI.Application.Featues.Notifications.Dtos;

namespace MovieAPI.Application.Featues.Notifications.Models;

public class NotificationListModel
{
    public IList<NotificationListDto> Items { get; set; }
}