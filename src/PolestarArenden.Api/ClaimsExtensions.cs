using System.Security.Claims;

namespace PolestarArenden.Api;

public static class ClaimsExtensions
{
    public static int GetUserId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirst("sub")?.Value ?? "0");

    public static int? GetWorkshopId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirst("workshopId")?.Value, out var id) ? id : null;
}
