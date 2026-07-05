using Bla.TaskManager.Application.Auth;

namespace Bla.TaskManager.UnitTests.Auth;

internal sealed class FakePasswordHasher : IPasswordHasher
{
    public string Hash(string password)
    {
        return $"hashed::{password}";
    }

    public bool Verify(string password, string passwordHash)
    {
        return passwordHash == Hash(password);
    }
}