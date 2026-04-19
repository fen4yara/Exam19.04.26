using Exam.Models;

namespace Exam.Services;

public sealed class UserSession
{
    public UserDto? Current { get; private set; }

    public void SetUser(UserDto user) => Current = user;

    public void Clear() => Current = null;

    public bool CanEditServices =>
        Current?.Role is "Moderator" or "Administrator";
}
