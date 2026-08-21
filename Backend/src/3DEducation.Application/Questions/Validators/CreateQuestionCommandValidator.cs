using FluentValidation;
using _3DEducation.Application.Questions.Commands;
using _3DEducation.Domain.Enums;

namespace _3DEducation.Application.Questions.Validators;

public class CreateQuestionCommandValidator : AbstractValidator<CreateQuestionCommand>
{
    public CreateQuestionCommandValidator()
    {
        RuleFor(c => c.Text).NotEmpty();

        RuleFor(c => c).Custom((command, context) =>
        {
            switch (command.Type)
            {
                case QuestionType.SingleChoice:
                    if (command.Answers.Count < 2)
                    {
                        context.AddFailure("Answers", "SingleChoice requires at least 2 answers");
                    }
                    else if (command.Answers.Count(a => a.IsCorrect) != 1)
                    {
                        context.AddFailure("Answers", "SingleChoice requires exactly 1 correct answer");
                    }
                    break;

                case QuestionType.MultipleChoice:
                    if (command.Answers.Count < 2)
                    {
                        context.AddFailure("Answers", "MultipleChoice requires at least 2 answers");
                    }
                    else if (!command.Answers.Any(a => a.IsCorrect))
                    {
                        context.AddFailure("Answers", "MultipleChoice requires at least 1 correct answer");
                    }
                    break;

                case QuestionType.Text:
                    if (command.Answers.Count > 0)
                    {
                        context.AddFailure("Answers", "Text questions must not have predefined answers");
                    }
                    break;
            }
        });
    }
}
