using _3DEducation.Application.Common.Interfaces;

namespace _3DEducation.Application.UnitTests;

public class FakeCurrentUserService : ICurrentUserService
{
    public FakeCurrentUserService(int? userId = null, string? role = null)
    {
        UserId = userId;
        Role = role;
    }

    public int? UserId { get; }
    public string? Role { get; }
}
