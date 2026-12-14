using System.ComponentModel.DataAnnotations;

namespace PolestarArenden.Application.Auth;

public class LoginRequest
{
    [Required(ErrorMessage = "E-post måste fyllas i")]
    [EmailAddress(ErrorMessage = "Ogiltig e-post")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Lösenord måste fyllas i")]
    public string Password { get; set; } = "";
}

public record LoginResponse(string Token, UserDto User);

// Det som visas om en användare. Lösenordshash skickas aldrig ut.
public record UserDto(int Id, string Email, string Name, string Role, int? WorkshopId, string? WorkshopName);
