using _3DEducation.Infrastructure.Security;
using Xunit;

namespace _3DEducation.Application.UnitTests.Auth;

public class PasswordHasherTests
{
    [Fact]
    public void Verify_CorrectPassword_ReturnsTrue()
    {
        var hasher = new PasswordHasher();
        var hash = hasher.Hash("Password123!");

        Assert.True(hasher.Verify("Password123!", hash));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        var hasher = new PasswordHasher();
        var hash = hasher.Hash("Password123!");

        Assert.False(hasher.Verify("WrongPassword1!", hash));
    }

    [Fact]
    public void Hash_SamePasswordTwice_ProducesDifferentHashes()
    {
        var hasher = new PasswordHasher();

        var hash1 = hasher.Hash("Password123!");
        var hash2 = hasher.Hash("Password123!");

        Assert.NotEqual(hash1, hash2);
    }
}
