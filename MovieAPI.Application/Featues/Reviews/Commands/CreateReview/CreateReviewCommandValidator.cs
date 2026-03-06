using FluentValidation;

namespace MovieAPI.Application.Featues.Reviews.Commands.CreateReview
{
    public class CreateReviewCommandValidator : AbstractValidator<CreateReviewCommand>
    {
        public CreateReviewCommandValidator()
        {
            RuleFor(c => c.ReviewComment).NotEmpty().MinimumLength(2);
            RuleFor(c => c.LikeCount).NotEmpty().GreaterThan(0);
            
        }
    }
}