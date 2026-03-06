using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Notifications.Models;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Notifications.Queries.GetListNotification;

public class GetListNotificationQuery : IRequest<NotificationListModel>
{

    public class GetListNotificationQueryHandler : IRequestHandler<GetListNotificationQuery, NotificationListModel>
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IMapper _mapper;

        public GetListNotificationQueryHandler(INotificationRepository notificationRepository, IMapper mapper)
        {
            _notificationRepository = notificationRepository;
            _mapper = mapper;
        }

        public async Task<NotificationListModel> Handle(GetListNotificationQuery request, CancellationToken cancellationToken)
        {
            List<Notification?> notifications = (List<Notification?>)await _notificationRepository.GetAllAsync();
            NotificationListModel mappedNotificationListModel = _mapper.Map<NotificationListModel>(notifications);
            return mappedNotificationListModel;
        }
    }
}