using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Application.Auth;

public class AuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordService _passwords;
    private readonly ITokenService _tokens;

    public AuthService(IUserRepository users, IPasswordService passwords, ITokenService tokens)
    {
        _users = users;
        _passwords = passwords;
        _tokens = tokens;
    }

    // Returnerar null om e-post eller lösenord är fel.
    // Vi säger inte vilket av dem som är fel, då kan ingen gissa vilka e-postadresser som finns.
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email);
        if (user == null || !_passwords.Verify(user, request.Password))
        {
            return null;
        }

        return new LoginResponse(_tokens.CreateToken(user), ToDto(user));
    }

    public async Task<UserDto?> GetMeAsync(int userId)
    {
        var user = await _users.GetByIdAsync(userId);
        return user == null ? null : ToDto(user);
    }

    public static UserDto ToDto(User user) =>
        new(user.Id, user.Email, user.Name, user.Role.ToString(), user.WorkshopId, user.Workshop?.Name);
}
