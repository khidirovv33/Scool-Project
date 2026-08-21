using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using _3DEducation.Application.Users.Commands;
using _3DEducation.Application.Users.DTOs;
using _3DEducation.Application.Users.Queries;
using _3DEducation.Domain.Constants;

namespace _3DEducation.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = RoleNames.Admin)]
public class UsersController : ControllerBase
{
    private readonly GetUsersQueryHandler _getUsers;
    private readonly GetUserByIdQueryHandler _getUserById;
    private readonly UpdateUserCommandHandler _updateUser;
    private readonly DeleteUserCommandHandler _deleteUser;

    public UsersController(
        GetUsersQueryHandler getUsers,
        GetUserByIdQueryHandler getUserById,
        UpdateUserCommandHandler updateUser,
        DeleteUserCommandHandler deleteUser)
    {
        _getUsers = getUsers;
        _getUserById = getUserById;
        _updateUser = updateUser;
        _deleteUser = deleteUser;
    }

    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetAll(CancellationToken cancellationToken)
    {
        var users = await _getUsers.Handle(new GetUsersQuery(), cancellationToken);
        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var user = await _getUserById.Handle(new GetUserByIdQuery(id), cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<UserDto>> Update(int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateUserCommand(id, request.FirstName, request.LastName, request.RoleId);
        var user = await _updateUser.Handle(command, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _deleteUser.Handle(new DeleteUserCommand(id), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}

public record UpdateUserRequest(string FirstName, string LastName, int RoleId);
