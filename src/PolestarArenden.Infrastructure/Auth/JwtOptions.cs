namespace PolestarArenden.Infrastructure.Auth;

public class JwtOptions
{
    public string Issuer { get; set; } = "polestar-arenden";
    public string Audience { get; set; } = "polestar-arenden";

    // Nyckeln ligger aldrig i repot. Den sätts med miljövariabeln Jwt__Key.
    public string Key { get; set; } = "";
    public int ExpiresMinutes { get; set; } = 60;
}
