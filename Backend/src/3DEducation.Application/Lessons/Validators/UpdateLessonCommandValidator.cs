using FluentValidation;
using _3DEducation.Application.Lessons.Commands;

namespace _3DEducation.Application.Lessons.Validators;

public class UpdateLessonCommandValidator : AbstractValidator<UpdateLessonCommand>
{
    public UpdateLessonCommandValidator()
    {
        RuleFor(c => c.Title).NotEmpty().MaximumLength(200);
    }
}
