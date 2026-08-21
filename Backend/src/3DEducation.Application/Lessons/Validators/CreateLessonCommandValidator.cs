using FluentValidation;
using _3DEducation.Application.Lessons.Commands;

namespace _3DEducation.Application.Lessons.Validators;

public class CreateLessonCommandValidator : AbstractValidator<CreateLessonCommand>
{
    public CreateLessonCommandValidator()
    {
        RuleFor(c => c.Title).NotEmpty().MaximumLength(200);
    }
}
