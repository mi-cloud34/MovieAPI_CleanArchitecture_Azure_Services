
using Core.Mailing;
using Core.Security.Dtos;
using Core.Security.Entities;
using Core.Security.Hashing;
using Core.Security.JWT;
using MediatR;
using Microsoft.Azure.Amqp.Framing;
using MovieAPI.Application.Featues.Auths.Dtos;
using MovieAPI.Application.Featues.Auths.Dtos.EventAuthBus;
using MovieAPI.Application.Featues.Auths.Rules;
using MovieAPI.Application.Featues.Users.Constants;
using MovieAPI.Application.Services.AuthService;
using MovieAPI.Application.Services.AzureBus;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Auths.Commands.Register;

public class RegisterCommand : IRequest<RegisteredDto>
{
    public UserForRegisterDto UserForRegisterDto { get; set; }
    public string IPAddress { get; set; }

    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisteredDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAuthService _authService;
        private readonly AuthBusinessRules _authBusinessRules;
        private readonly IAzureBusService<User> _azureBusService;
        private readonly IMailService _mailService;

        public RegisterCommandHandler(IUserRepository userRepository, IAuthService authService,
                                      AuthBusinessRules authBusinessRules ,IAzureBusService<User> azureBusService ,IMailService mailService)
        {
            _userRepository = userRepository;
            _authService = authService;
            _authBusinessRules = authBusinessRules;
            _azureBusService = azureBusService;
            _mailService = mailService;
        }

        public async Task<RegisteredDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            await _authBusinessRules.UserEmailShouldBeNotExists(request.UserForRegisterDto.Email);

            byte[] passwordHash, passwordSalt;
            HashingHelper.CreatePasswordHash(request.UserForRegisterDto.Password, out passwordHash, out passwordSalt);
            User newUser = new()
            {
                Email = request.UserForRegisterDto.Email,
                FirstName = request.UserForRegisterDto.FirstName,
                LastName = request.UserForRegisterDto.LastName,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                Status = true
            };
            User createdUser = await _userRepository.AddAsync(newUser);

            AccessToken createdAccessToken = await _authService.CreateAccessToken(createdUser);

            RefreshToken createdRefreshToken = await _authService.CreateRefreshToken(createdUser, request.IPAddress);
            RefreshToken addedRefreshToken = await _authService.AddRefreshToken(createdRefreshToken);

            RegisteredDto registeredDto = new()
                { AccessToken = createdAccessToken, RefreshToken = addedRefreshToken };
            if (registeredDto == null) return null;
            var userCreatedEvent = new CreatedEventUser()
            {
                Id = createdUser.Id,
                CreatedAt = DateTime.Now,
                FirstName = createdUser.FirstName,
                LastName = createdUser.LastName,
                Email = createdUser.Email

            };
            if (registeredDto != null)
            {
                await _azureBusService.CreateQueeIfNotExists(UserMessage.UserCreatedQuee);
                await _azureBusService.sendMessageToQuee(userCreatedEvent, UserMessage.UserCreatedQuee);

            }
            Mail mail = new Mail()
            {
                Subject = UserMessage.UserMailSubject,
                TextBody = UserMessage.UserMailBody,
                //HtmlBody="",
                //Attachments=
                ToFullName = createdUser.FirstName,
                ToEmail = createdUser.Email,

            };
            await _azureBusService.ConsumerQuee<CreatedEventUser>(UserMessage.UserCreatedQuee, i =>
            {
              //  Console.WriteLine($"UserCreate Event Receivid with id :${i.Id} userName:${i.FirstName} userLastName:${i.LastName}");
                userCreatedEvent.Id = i.Id;
                userCreatedEvent.FirstName = i.FirstName;
                userCreatedEvent.LastName = i.LastName;
                userCreatedEvent.Email = i.Email;
                userCreatedEvent.CreatedDate = DateTime.Now;
                _mailService.SendMail(mail);
            });
            return registeredDto;
        }
            
        }
    }
