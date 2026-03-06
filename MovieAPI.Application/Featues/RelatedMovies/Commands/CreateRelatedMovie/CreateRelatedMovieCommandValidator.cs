using FluentValidation;

namespace MovieAPI.Application.Featues.RelatedMovies.Commands.CreateRelatedMovie
{
    public class CreateRelatedMovieCommandValidator : AbstractValidator<CreateRelatedMovieCommand>
    {
        public CreateRelatedMovieCommandValidator()
        {
          
            RuleFor(c => c.MovieId).NotEmpty();
          
        }
    }
}