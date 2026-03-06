using Core.Security.Entities;
using MediatR;
using MovieAPI.Application.Featues.Auths.Rules;
using MovieAPI.Application.Services.Repositories;

namespace MovieAPI.Application.Featues.Auths.Commands.VerifyEmailAuthenticator;

public class VerifyEmailAuthenticatorCommand : IRequest
{
    public string ActivationKey { get; set; }

    public class VerifyEmailAuthenticatorCommandHandler : IRequestHandler<VerifyEmailAuthenticatorCommand>
    {
        private readonly IEmailAuthenticatorRepository _emailAuthenticatorRepository;
        private readonly AuthBusinessRules _authBusinessRules;

        public VerifyEmailAuthenticatorCommandHandler(IEmailAuthenticatorRepository emailAuthenticatorRepository,
                                                      AuthBusinessRules authBusinessRules)
        {
            _emailAuthenticatorRepository = emailAuthenticatorRepository;
            _authBusinessRules = authBusinessRules;
        }

        public async Task Handle(VerifyEmailAuthenticatorCommand request, CancellationToken cancellationToken)
        {
            EmailAuthenticator? emailAuthenticator =
                await _emailAuthenticatorRepository.GetAsync(
                    e => e.ActivationKey == request.ActivationKey);
            await _authBusinessRules.EmailAuthenticatorShouldBeExists(emailAuthenticator);
            await _authBusinessRules.EmailAuthenticatorActivationKeyShouldBeExists(emailAuthenticator);

            emailAuthenticator.ActivationKey = null;
            emailAuthenticator.IsVerified = true;
            await _emailAuthenticatorRepository.UpdateAsync(emailAuthenticator);

           
        }
    }
}