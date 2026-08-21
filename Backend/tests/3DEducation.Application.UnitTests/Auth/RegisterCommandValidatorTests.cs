using _3DEducation.Application.Auth.Commands;
using _3DEducation.Application.Auth.Validators;
using _3DEducation.Domain.Entities;
using Xunit;

namespace _3DEducation.Application.UnitTests.Auth;

public class RegisterCommandValidatorTests
{
    [Fact]
    public async Task Validate_UniqueEmailAndStrongPassword_IsValid()
    {
        await using var context = TestDbContextFactory.Create();
        var validator = new RegisterCommandValidator(context);

        var command = new RegisterCommand("John", "Doe", "john@example.com", "Password123!");

        var result = await validator.ValidateAsync(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_DuplicateEmail_IsInvalid()
    {
        await using var context = TestDbContextFactory.Create();
        var (_, teacher, _) = await TestDbContextFactory.SeedRolesAsync(context);

        context.Users.Add(new User
        {
            FirstName = "Existing", LastName = "User", Email = "john@example.com",
            PasswordHash = "hash", Role = teacher, RoleId = teacher.Id,
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        var validator = new RegisterCommandValidator(context);
        var command = new RegisterCommand("John", "Doe", "john@example.com", "Password123!");

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Email");
    }

    [Theory]
    [InlineData("short1")]
    [InlineData("nouppercase123")]
    [InlineData("NOLOWERCASE123")]
    [InlineData("NoDigitsHere")]
    public async Task Validate_WeakPassword_IsInvalid(string password)
    {
        await using var context = TestDbContextFactory.Create();
        var validator = new RegisterCommandValidator(context);

        var command = new RegisterCommand("John", "Doe", "john@example.com", password);

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Password");
    }
}
