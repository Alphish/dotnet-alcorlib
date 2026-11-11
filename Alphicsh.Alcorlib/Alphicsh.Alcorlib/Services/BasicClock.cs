
using System.Diagnostics.CodeAnalysis;

namespace Alphicsh.Alcorlib.Services;

// excluding the clock from the test coverage,
// as the service relies on a state that cannot be easily controlled during tests
[ExcludeFromCodeCoverage]
public class BasicClock : IClock
{
    public DateTimeOffset Now => DateTimeOffset.Now;
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
