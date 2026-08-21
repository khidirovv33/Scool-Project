using _3DEducation.Application.Questions.Commands;
using _3DEducation.Application.Questions.Validators;
using _3DEducation.Domain.Enums;
using Xunit;

namespace _3DEducation.Application.UnitTests.Questions;

public class CreateQuestionCommandValidatorTests
{
    private readonly CreateQuestionCommandValidator _validator = new();

    [Fact]
    public async Task Validate_SingleChoiceWithOneCorrectAnswer_IsValid()
    {
        var command = new CreateQuestionCommand(1, "What is the tallest peak?", QuestionType.SingleChoice,
            new List<AnswerInput> { new("Ismoil Somoni Peak", true), new("K2", false) });

        var result = await _validator.ValidateAsync(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_SingleChoiceWithTwoCorrectAnswers_IsInvalid()
    {
        var command = new CreateQuestionCommand(1, "Question", QuestionType.SingleChoice,
            new List<AnswerInput> { new("A", true), new("B", true) });

        var result = await _validator.ValidateAsync(command);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_SingleChoiceWithOneAnswer_IsInvalid()
    {
        var command = new CreateQuestionCommand(1, "Question", QuestionType.SingleChoice,
            new List<AnswerInput> { new("A", true) });

        var result = await _validator.ValidateAsync(command);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_MultipleChoiceWithNoCorrectAnswers_IsInvalid()
    {
        var command = new CreateQuestionCommand(1, "Question", QuestionType.MultipleChoice,
            new List<AnswerInput> { new("A", false), new("B", false) });

        var result = await _validator.ValidateAsync(command);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_TextQuestionWithAnswers_IsInvalid()
    {
        var command = new CreateQuestionCommand(1, "Explain why mountains form", QuestionType.Text,
            new List<AnswerInput> { new("Should not be here", true) });

        var result = await _validator.ValidateAsync(command);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Validate_TextQuestionWithoutAnswers_IsValid()
    {
        var command = new CreateQuestionCommand(1, "Explain why mountains form", QuestionType.Text, new List<AnswerInput>());

        var result = await _validator.ValidateAsync(command);

        Assert.True(result.IsValid);
    }
}
