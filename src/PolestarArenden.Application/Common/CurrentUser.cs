using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Application.Common;

// Den inloggade användaren, från JWT-token.
public record CurrentUser(int Id, Role Role, int? WorkshopId);

public interface IClock
{
    DateTime UtcNow { get; }
}
