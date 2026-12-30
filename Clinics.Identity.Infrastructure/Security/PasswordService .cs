using Clinics.Identity.Application.Auth.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Clinics.Identity.Infrastructure.Security;

public class PasswordService : IPasswordService
{
    private static readonly object DummyUser = new();
    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string password)
    {
        return _hasher.HashPassword(DummyUser, password);
    }

    public bool Verify(string passwordHash, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(DummyUser, passwordHash, providedPassword);
        return result != PasswordVerificationResult.Failed;
    }
}