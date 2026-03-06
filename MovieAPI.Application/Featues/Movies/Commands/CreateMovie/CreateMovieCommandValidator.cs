using FluentValidation;

namespace MovieAPI.Application.Featues.Movies.Commands.CreateMovie
{
    public class CreateMovieCommandValidator : AbstractValidator<CreateMovieCommand>
    {
        public CreateMovieCommandValidator()
        {
           
            RuleFor(c => c.Description).NotEmpty().MinimumLength(2);
            RuleFor(c => c.Title).NotEmpty().MaximumLength(15);
            
        }
    }
}