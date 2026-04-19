using Exam.Core;

namespace Exam.Tests;

public class PasswordHasherTests
{
    [Fact]
    public void Hash_is_deterministic()
    {
        var a = PasswordHasher.HashSha256Hex("Admin123!");
        var b = PasswordHasher.HashSha256Hex("Admin123!");
        Assert.Equal(a, b);
    }

    [Fact]
    public void Verify_accepts_matching_password()
    {
        var hash = PasswordHasher.HashSha256Hex("secret");
        Assert.True(PasswordHasher.Verify("secret", hash));
    }

    [Fact]
    public void Verify_rejects_wrong_password()
    {
        var hash = PasswordHasher.HashSha256Hex("secret");
        Assert.False(PasswordHasher.Verify("other", hash));
    }
}
