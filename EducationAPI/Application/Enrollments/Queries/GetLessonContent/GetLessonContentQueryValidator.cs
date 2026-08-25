using FluentValidation;
using System;

namespace Application.Enrollments.Queries.GetLessonContent
{
    public class GetLessonContentQueryValidator : AbstractValidator<GetLessonContentQuery>
    {
        public GetLessonContentQueryValidator()
        {
            RuleFor(x => x.CourseId)
                .NotEmpty().WithMessage("CourseId is required.")
                .NotEqual(Guid.Empty).WithMessage("CourseId must be a valid GUID.");

            RuleFor(x => x.LessonId)
                .NotEmpty().WithMessage("LessonId is required.")
                .NotEqual(Guid.Empty).WithMessage("LessonId must be a valid GUID.");
        }
    }
}
