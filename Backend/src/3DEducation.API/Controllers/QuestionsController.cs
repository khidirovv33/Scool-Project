using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using _3DEducation.Application.Questions.Commands;
using _3DEducation.Application.Questions.DTOs;
using _3DEducation.Application.Questions.Queries;
using _3DEducation.Domain.Constants;
using _3DEducation.Domain.Enums;

namespace _3DEducation.API.Controllers;

[ApiController]
public class QuestionsController : ControllerBase
{
    private readonly GetLessonStepQuestionsQueryHandler _getStepQuestions;
    private readonly GetQuestionByIdQueryHandler _getQuestionById;
    private readonly CreateQuestionCommandHandler _createQuestion;
    private readonly UpdateQuestionCommandHandler _updateQuestion;
    private readonly DeleteQuestionCommandHandler _deleteQuestion;

    public QuestionsController(
        GetLessonStepQuestionsQueryHandler getStepQuestions,
        GetQuestionByIdQueryHandler getQuestionById,
        CreateQuestionCommandHandler createQuestion,
        UpdateQuestionCommandHandler updateQuestion,
        DeleteQuestionCommandHandler deleteQuestion)
    {
        _getStepQuestions = getStepQuestions;
        _getQuestionById = getQuestionById;
        _createQuestion = createQuestion;
        _updateQuestion = updateQuestion;
        _deleteQuestion = deleteQuestion;
    }

    [HttpGet("api/lesson-steps/{stepId:int}/questions")]
    public async Task<ActionResult<List<QuestionDto>>> GetByStep(int stepId, CancellationToken cancellationToken)
    {
        var questions = await _getStepQuestions.Handle(new GetLessonStepQuestionsQuery(stepId), cancellationToken);
        return Ok(questions);
    }

    [HttpGet("api/questions/{id:int}")]
    public async Task<ActionResult<QuestionDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var question = await _getQuestionById.Handle(new GetQuestionByIdQuery(id), cancellationToken);
        return question is null ? NotFound() : Ok(question);
    }

    [Authorize(Roles = RoleNames.Teacher)]
    [HttpPost("api/lesson-steps/{stepId:int}/questions")]
    public async Task<ActionResult<QuestionDto>> Create(int stepId, CreateQuestionRequest request, CancellationToken cancellationToken)
    {
        var answers = request.Answers.Select(a => new AnswerInput(a.Text, a.IsCorrect)).ToList();
        var command = new CreateQuestionCommand(stepId, request.Text, request.Type, answers);

        var question = await _createQuestion.Handle(command, cancellationToken);
        return question is null ? NotFound() : Ok(question);
    }

    [Authorize(Roles = RoleNames.Teacher)]
    [HttpPut("api/questions/{id:int}")]
    public async Task<ActionResult<QuestionDto>> Update(int id, UpdateQuestionRequest request, CancellationToken cancellationToken)
    {
        var answers = request.Answers.Select(a => new AnswerInput(a.Text, a.IsCorrect)).ToList();
        var command = new UpdateQuestionCommand(id, request.Text, request.Type, answers);

        var question = await _updateQuestion.Handle(command, cancellationToken);
        return question is null ? NotFound() : Ok(question);
    }

    [Authorize(Roles = RoleNames.Teacher)]
    [HttpDelete("api/questions/{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _deleteQuestion.Handle(new DeleteQuestionCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}

public record AnswerRequest(string Text, bool IsCorrect);
public record CreateQuestionRequest(string Text, QuestionType Type, List<AnswerRequest> Answers);
public record UpdateQuestionRequest(string Text, QuestionType Type, List<AnswerRequest> Answers);
