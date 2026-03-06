using FluentValidation;

namespace MovieAPI.Application.Featues.Tags.Commands.CreateTag
{
    public class CreateTagCommandValidator : AbstractValidator<CreateTagCommand>
    {
        public CreateTagCommandValidator()
        {
            RuleFor(c => c.Title).NotEmpty().MinimumLength(2);
           
        }
    }
}