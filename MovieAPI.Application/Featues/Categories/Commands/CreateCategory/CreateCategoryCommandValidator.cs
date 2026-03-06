using FluentValidation;

namespace MovieAPI.Application.Featues.Categories.Commands.CreateCategory
{
    public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator()
        {
            RuleFor(c => c.CategoryName).NotEmpty().MinimumLength(2);
            RuleFor(c => c.Description).NotEmpty().MinimumLength(2);
           
        }
    }
}