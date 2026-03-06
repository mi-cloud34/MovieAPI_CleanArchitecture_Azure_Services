using AutoMapper;
using MediatR;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Casts.Dtos;
using MovieAPI.Application.Featues.Notifications.Dtos;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Notifications.Queries.GetByIdNotfication;

public class GetByIdNotificationQuery : IRequest<NotificationDto>
{
    public int Id { get; set; }

    public class GetByIdNotificationQueryHandler : IRequestHandler<GetByIdNotificationQuery, NotificationDto>
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IMapper _mapper;
       
        public GetByIdNotificationQueryHandler(INotificationRepository notificationRepository, IMapper mapper
                                      )
        {
            _notificationRepository = notificationRepository;
            _mapper = mapper;
           
        }


        public async Task<NotificationDto> Handle(GetByIdNotificationQuery request, CancellationToken cancellationToken)
        {
          
            Notification notification = await _notificationRepository.GetAsync(b => b.Id == request.Id);
            NotificationDto notificationDto = _mapper.Map<NotificationDto>(notification);
            return notificationDto;
        }
    }
}