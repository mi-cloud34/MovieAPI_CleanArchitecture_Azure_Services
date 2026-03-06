using FluentValidation;

namespace MovieAPI.Application.Featues.Series.Commands.CreateSerie
{
    public class CreateSerieCommandValidator : AbstractValidator<CreateSerieCommand>
    {
        public CreateSerieCommandValidator()
        {
            RuleFor(c => c.Title).NotEmpty().MinimumLength(2);
            RuleFor(c => c.Rating).NotEmpty().GreaterThan(1);
            RuleFor(c => c.Description).NotEmpty().MinimumLength(3);

        }
    }
}