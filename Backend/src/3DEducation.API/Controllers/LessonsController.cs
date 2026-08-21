using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using _3DEducation.Application.Lessons.Commands;
using _3DEducation.Application.Lessons.DTOs;
using _3DEducation.Application.Lessons.Queries;
using _3DEducation.Domain.Constants;
using _3DEducation.Domain.Enums;

namespace _3DEducation.API.Controllers;

[ApiController]
[Route("api/lessons")]
public class LessonsController : ControllerBase
{
    private readonly GetLessonsQueryHandler _getLessons;
    private readonly GetLessonByIdQueryHandler _getLessonById;
    private readonly CreateLessonCommandHandler _createLesson;
    private readonly UpdateLessonCommandHandler _updateLesson;
    private readonly DeleteLessonCommandHandler _deleteLesson;
    private readonly CreateLessonStepCommandHandler _createStep;
    private readonly UpdateLessonStepCommandHandler _updateStep;
    private readonly DeleteLessonStepCommandHandler _deleteStep;

    public LessonsController(
        GetLessonsQueryHandler getLessons,
        GetLessonByIdQueryHandler getLessonById,
        CreateLessonCommandHandler createLesson,
        UpdateLessonCommandHandler updateLesson,
        DeleteLessonCommandHandler deleteLesson,
        CreateLessonStepCommandHandler createStep,
        UpdateLessonStepCommandHandler updateStep,
        DeleteLessonStepCommandHandler deleteStep)
    {
        _getLessons = getLessons;
        _getLessonById = getLessonById;
        _createLesson = createLesson;
        _updateLesson = updateLesson;
        _deleteLesson = deleteLesson;
        _createStep = createStep;
        _updateStep = updateStep;
        _deleteStep = deleteStep;
    }

    [HttpGet]
    public async Task<ActionResult<List<LessonDto>>> GetAll(CancellationToken cancellationToken)
    {
        var lessons = await _getLessons.Handle(new GetLessonsQuery(), cancellationToken);
        return Ok(lessons);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LessonDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var lesson = await _getLessonById.Handle(new GetLessonByIdQuery(id), cancellationToken);
        return lesson is null ? NotFound() : Ok(lesson);
    }

    [Authorize(Roles = RoleNames.Teacher)]
    [HttpPost]
    public async Task<ActionResult<LessonDto>> Create(CreateLessonRequest request, CancellationToken cancellationToken)
    {
        var lesson = await _createLesson.Handle(new CreateLessonCommand(request.Title, request.Description), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = lesson.Id }, lesson);
    }

    [Authorize(Roles = RoleNames.Teacher)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<LessonDto>> Update(int id, UpdateLessonRequest request, CancellationToken cancellationToken)
    {
        var lesson = await _updateLesson.Handle(new UpdateLessonCommand(id, request.Title, request.Description), cancellationToken);
        return lesson is null ? NotFound() : Ok(lesson);
    }

    [Authorize(Roles = RoleNames.Teacher)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _deleteLesson.Handle(new DeleteLessonCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [Authorize(Roles = RoleNames.Teacher)]
    [HttpPost("{lessonId:int}/steps")]
    public async Task<ActionResult<LessonStepDto>> CreateStep(int lessonId, CreateLessonStepRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateLessonStepCommand(
            lessonId, request.Order, request.Title, request.Description,
            request.Latitude, request.Longitude, request.Zoom, request.ObjectId, request.ObjectType, request.Duration);

        var step = await _createStep.Handle(command, cancellationToken);
        return step is null ? NotFound() : Ok(step);
    }

    [Authorize(Roles = RoleNames.Teacher)]
    [HttpPut("{lessonId:int}/steps/{stepId:int}")]
    public async Task<ActionResult<LessonStepDto>> UpdateStep(int lessonId, int stepId, UpdateLessonStepRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateLessonStepCommand(
            stepId, request.Order, request.Title, request.Description,
            request.Latitude, request.Longitude, request.Zoom, request.ObjectId, request.ObjectType, request.Duration);

        var step = await _updateStep.Handle(command, cancellationToken);
        return step is null ? NotFound() : Ok(step);
    }

    [Authorize(Roles = RoleNames.Teacher)]
    [HttpDelete("{lessonId:int}/steps/{stepId:int}")]
    public async Task<IActionResult> DeleteStep(int lessonId, int stepId, CancellationToken cancellationToken)
    {
        var deleted = await _deleteStep.Handle(new DeleteLessonStepCommand(stepId), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}

public record CreateLessonRequest(string Title, string? Description);
public record UpdateLessonRequest(string Title, string? Description);

public record CreateLessonStepRequest(
    int Order, string Title, string? Description,
    double Latitude, double Longitude, float Zoom,
    int? ObjectId, GeoObjectType? ObjectType, int Duration);

public record UpdateLessonStepRequest(
    int Order, string Title, string? Description,
    double Latitude, double Longitude, float Zoom,
    int? ObjectId, GeoObjectType? ObjectType, int Duration);
