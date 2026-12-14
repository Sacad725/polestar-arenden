using PolestarArenden.Application.Common;

namespace PolestarArenden.Infrastructure;

public class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
