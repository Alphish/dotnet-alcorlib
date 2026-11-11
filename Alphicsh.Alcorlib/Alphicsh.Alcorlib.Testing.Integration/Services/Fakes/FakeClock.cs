using System;
using Alphicsh.Alcorlib.Services;

namespace Alphicsh.Alcorlib.Testing.Services.Fakes;

public class FakeClock : IClock
{
    private DateTimeOffset? _now;

    public DateTimeOffset Now => _now ?? throw new InvalidOperationException($"The current time wasn't specified.");
    public DateTimeOffset UtcNow => Now.ToUniversalTime();

    public void SetTo(DateTimeOffset now)
    {
        _now = now;
    }

    public void SetTo(int year, int month, int day, int hours = 0, int minutes = 0, int seconds = 0, TimeSpan? offset = null)
    {
        SetTo(new DateTimeOffset(year, month, day, hours, minutes, seconds, offset ?? TimeSpan.Zero));
    }
}
