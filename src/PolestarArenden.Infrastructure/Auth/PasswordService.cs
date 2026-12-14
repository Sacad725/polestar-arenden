using Microsoft.AspNetCore.Identity;
using PolestarArenden.Application.Auth;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Infrastructure.Auth;

// Använder PasswordHasher från ASP.NET Core Identity (PBKDF2 med salt).
public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(User user, string password) => _hasher.HashPassword(user, password);

    public bool Verify(User user, string password) =>
        _hasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Failed;
}
