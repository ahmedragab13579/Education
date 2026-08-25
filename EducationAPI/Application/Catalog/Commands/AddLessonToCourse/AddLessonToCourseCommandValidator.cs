using FluentValidation;

namespace Application.Catalog.Commands.AddLessonToCourse
{
    public class AddLessonToCourseCommandValidator : AbstractValidator<AddLessonToCourseCommand>
    {
        public AddLessonToCourseCommandValidator()
        {
            RuleFor(x => x.CourseId)
                .NotEmpty().WithMessage("Course ID is required.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Lesson title is required.")
                .MaximumLength(200).WithMessage("Lesson title must not exceed 200 characters.");

            RuleFor(x => x.DurationInMinutes)
                .GreaterThan(0).WithMessage("Duration must be greater than zero.");

            RuleFor(x => x.VideoUrl)
                .NotEmpty().WithMessage("Video URL is required.");

            RuleFor(x => x.Order)
                .GreaterThanOrEqualTo(1).WithMessage("Order must be at least 1.");
        }
    }
}
