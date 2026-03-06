
using AutoMapper;
using Core.FileStorage;
using Core.Mailing;
using MediatR;
using Microsoft.AspNetCore.Http;
using MovieApi.Domain.Entities;
using MovieAPI.Application.Featues.Casts.Dtos;
using MovieAPI.Application.Featues.Movies.Constant;
using MovieAPI.Application.Featues.Movies.Dtos;
using MovieAPI.Application.Featues.Movies.Dtos.EventNotificationBus;
using MovieAPI.Application.Featues.Reviews.Dtos;
using MovieAPI.Application.Featues.Users.Constants;
using MovieAPI.Application.Services.AzureBus;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Application.Services.SemantikKernelService;
using MovieAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace MovieAPI.Application.Featues.Movies.Commands.CreateMovie
{
    public class CreateMovieCommand:IRequest<CreatedMovieDto>
    {
        public string Title { get; set; }
        public decimal Rating { get; set; }
        public string Description { get; set; }
        public int Duration { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string CreatedYear { get; set; }
        public string Status { get; set; }
        public int CategoryId { get; set; }
        public IFormFile? Files { get; set; }
        public class CreateMovieCommandHandler : IRequestHandler<CreateMovieCommand, CreatedMovieDto>
        {
            IMovieRepository _movieRepository;
           
            private readonly IMapper _mapper;
            private readonly IStorageService _storageServices;
            private readonly INotificationRepository _notificationRepository;
            private readonly IAzureBusService<Notification> _azureBusService;
            private readonly IMailService _mailService;
            private readonly ISemanticKernelService _semanticKernelService;
            public CreateMovieCommandHandler(IMovieRepository movieRepository, IMapper mapper, IStorageService storageServices, INotificationRepository notificationRepository,IAzureBusService<Notification> azureBusService,IMailService mailService,ISemanticKernelService semanticKernelService)
            {
                _movieRepository = movieRepository;
                _mapper = mapper;
                _storageServices = storageServices;
                _notificationRepository = notificationRepository;
                _azureBusService = azureBusService;
                _mailService = mailService;
                _semanticKernelService = semanticKernelService; 
            }

            public async Task<CreatedMovieDto> Handle(CreateMovieCommand request, CancellationToken cancellationToken)
            {
                Movie mappedMovie = _mapper.Map<Movie>(request);

                // var prompt = File.ReadAllText("MovieAPI.Infrastructure/Movie/Prompt/MovieSummary.txt");
                string prompt = $"""
You are a professional movie editor.

Improve the following movie description:
- Make it fluent
- Fix grammar
- Keep original meaning
- Do NOT add fake information
- Do NOT change movie facts

Movie title: {mappedMovie.Title}

Original description:
{mappedMovie.Description}

Return only the improved description.
""";
                
                string aiSummary = await _semanticKernelService.RunPromptAsync(
                   prompt,
                    new Dictionary<string, string>
                    {
                        ["title"] = mappedMovie.Title,
                        ["description"] = mappedMovie.Description
                    });
                if (!string.IsNullOrWhiteSpace(aiSummary))
                {
                    mappedMovie.Description = aiSummary;
                }

                List<( string fileName, string pathOrContainerName)> result = 
                 await _storageServices.UploadsAsync("movie-images", (IFormFileCollection)request.Files);
              //  FileShare=== public IFormCollection? Files { get; set; }
            mappedMovie.MovieImages = new List<MovieImages>()
                {
                   new MovieImages(){

                       Name = result[0].fileName,
                       Path = result[0].pathOrContainerName,
                       Storage = _storageServices.StorageName,
                   }
                };
                Movie createMovie =await _movieRepository.AddAsync(mappedMovie);
                CreatedMovieDto createdMovieDto=_mapper.Map<CreatedMovieDto>(mappedMovie);
                CreatedEventNotification notificationCreateEvent = new CreatedEventNotification()
                {
                    Content="Create new Movie",
                    MovieName=createdMovieDto.MovieName,
                    User=createdMovieDto.User
                };
                if (createdMovieDto != null&notificationCreateEvent!=null)
                {
                    await _azureBusService.CreateQueeIfNotExists(NotificationMessage.NotificationCreatedQuee);
                    await _azureBusService.sendMessageToQuee(notificationCreateEvent, NotificationMessage.NotificationCreatedQuee);

                }
                Mail mail = new Mail()
                {
                    Subject = NotificationMessage.UserMailSubject,
                    TextBody = UserMessage.UserMailBody,
                    //HtmlBody="",
                    //Attachments=
                    ToFullName = createdMovieDto.User.FirstName,
                    ToEmail = createdMovieDto.User.Email,

                };
                Notification mappedNotification = _mapper.Map<Notification>(request);

                Notification createNotification = await _notificationRepository.AddAsync(mappedNotification);
                //CreatedNotificationDto createdNotificationDto = _mapper.Map<CreatedNotificationDto>(mappedNotification);
                await _azureBusService.ConsumerQuee<CreatedEventNotification>(NotificationMessage.NotificationCreatedQuee, i =>
                {
                    //  Console.WriteLine($"UserCreate Event Receivid with id :${i.Id} userName:${i.FirstName} userLastName:${i.LastName}");
                    notificationCreateEvent.Subject = i.Subject;
                    notificationCreateEvent.MovieName = i.MovieName;
                    notificationCreateEvent.User = i.User;
                    notificationCreateEvent.Id = i.Id;

                    
                    _mailService.SendMail(mail);
                });
               
                return createdMovieDto;    
                
            }
        }
    }
}
