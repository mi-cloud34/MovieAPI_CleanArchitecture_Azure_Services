using FluentValidation;
using MovieAPI.Application.Featues.Users.Commands.CreateUser;

namespace MovieAPI.Application.Featues.Casts.Commands.CreateCast
{
    public class CreateCastCommandValidator : AbstractValidator<CreateCastCommand>
    {
        public CreateCastCommandValidator()
        {
            RuleFor(c => c.Name).NotEmpty().MinimumLength(11);
            RuleFor(c => c.Surname).NotEmpty().MinimumLength(2);
            RuleFor(c => c.Title).NotEmpty().MinimumLength(20);
           
        }
    }
}