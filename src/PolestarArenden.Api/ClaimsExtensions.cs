using System.Security.Claims;
using PolestarArenden.Application.Common;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Api;

public static class ClaimsExtensions
{
    public static int GetUserId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirst("sub")?.Value ?? "0");

    // Bygger CurrentUser från token, så att Application-lagret vet vem som anropar.
    public static CurrentUser ToCurrentUser(this ClaimsPrincipal user)
    {
        var role = Enum.Parse<Role>(user.FindFirst("role")?.Value ?? "");
        int? workshopId = int.TryParse(user.FindFirst("workshopId")?.Value, out var id) ? id : null;
        return new CurrentUser(user.GetUserId(), role, workshopId);
    }
}
