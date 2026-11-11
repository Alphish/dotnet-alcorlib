using System;

namespace Alphicsh.Alcorlib.Services;

public interface IClock
{
    DateTimeOffset Now { get; }
    DateTimeOffset UtcNow { get; }
    DateOnly Today => DateOnly.FromDateTime(Now.DateTime);
    DateOnly UtcToday => DateOnly.FromDateTime(UtcNow.DateTime);
}
