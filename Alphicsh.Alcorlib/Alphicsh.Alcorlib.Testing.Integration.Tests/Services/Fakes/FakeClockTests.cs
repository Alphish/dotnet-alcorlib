using Alphicsh.Alcorlib.Services;

namespace Alphicsh.Alcorlib.Testing.Services.Fakes;

public class FakeClockTests
{
    // NOTE: here, FakeClock typed variable is needed for setup
    // whereas IClock typed variable is needed for accessing the time/day
    // the way the actual clock service would be accessed and using the default interface day methods
    // this leads to most tests having separate FakeClock and IClock variables for the same instance

    // in practice, application code will access the clock via IClock interface only
    // whereas tests will only need to set the FakeClock time without reading it back
    // so the IClock/FakeClock split present in these tests shouldn't come up in actual application and their tests

    // this test is an exception as it tests FakeClock itself, and neads to read back its outputs for verification

    [Fact]
    public void ShouldPreventAccessWithoutSetup()
    {
        IClock clock = new FakeClock();
        Action accessAttempt = () => { var value = clock.Now; };
        Assert.Throws<InvalidOperationException>(accessAttempt);
    }

    [Fact]
    public void ShouldSetupAndAccessProperUtcDate()
    {
        var fakeClock = new FakeClock();
        fakeClock.SetTo(new DateTimeOffset(2021, 02, 03, 12, 34, 56, TimeSpan.Zero));

        IClock clockService = fakeClock;
        Assert.True(clockService.Now.EqualsExact(new DateTimeOffset(2021, 02, 03, 12, 34, 56, TimeSpan.Zero)));
        Assert.True(clockService.UtcNow.EqualsExact(new DateTimeOffset(2021, 02, 03, 12, 34, 56, TimeSpan.Zero)));
        Assert.Equal(clockService.Today, new DateOnly(2021, 02, 03));
        Assert.Equal(clockService.UtcToday, new DateOnly(2021, 02, 03));
    }

    [Fact]
    public void ShouldSetupAndAccessSameDayLocalDate()
    {
        var fakeClock = new FakeClock();
        fakeClock.SetTo(new DateTimeOffset(2021, 02, 03, 18, 34, 56, TimeSpan.FromHours(6)));

        IClock clockService = fakeClock;
        Assert.True(clockService.Now.EqualsExact(new DateTimeOffset(2021, 02, 03, 18, 34, 56, TimeSpan.FromHours(6))));
        Assert.True(clockService.UtcNow.EqualsExact(new DateTimeOffset(2021, 02, 03, 12, 34, 56, TimeSpan.Zero)));
        Assert.Equal(clockService.Today, new DateOnly(2021, 02, 03));
        Assert.Equal(clockService.UtcToday, new DateOnly(2021, 02, 03));
    }

    [Fact]
    public void ShouldSetupAndAccessDifferentDayLocalDate()
    {
        var fakeClock = new FakeClock();
        fakeClock.SetTo(new DateTimeOffset(2021, 02, 04, 03, 34, 56, TimeSpan.FromHours(6)));

        IClock clockService = fakeClock;
        Assert.True(clockService.Now.EqualsExact(new DateTimeOffset(2021, 02, 04, 03, 34, 56, TimeSpan.FromHours(6))));
        Assert.True(clockService.UtcNow.EqualsExact(new DateTimeOffset(2021, 02, 03, 21, 34, 56, TimeSpan.Zero)));
        Assert.Equal(clockService.Today, new DateOnly(2021, 02, 04));
        Assert.Equal(clockService.UtcToday, new DateOnly(2021, 02, 03));
    }

    [Fact]
    public void ShouldSetupStartOfDayWithPrimitivesSetup()
    {
        var fakeClock = new FakeClock();
        fakeClock.SetTo(2021, 02, 03);

        IClock clockService = fakeClock;
        Assert.True(clockService.Now.EqualsExact(new DateTimeOffset(2021, 02, 03, 00, 00, 00, TimeSpan.Zero)));
        Assert.True(clockService.UtcNow.EqualsExact(new DateTimeOffset(2021, 02, 03, 00, 00, 00, TimeSpan.Zero)));
        Assert.Equal(clockService.Today, new DateOnly(2021, 02, 03));
        Assert.Equal(clockService.UtcToday, new DateOnly(2021, 02, 03));
    }

    [Fact]
    public void ShouldSetupDateAndTimeWithPrimitivesSetup()
    {
        var fakeClock = new FakeClock();
        fakeClock.SetTo(2021, 02, 03, 12, 34, 56);

        IClock clockService = fakeClock;
        Assert.True(clockService.Now.EqualsExact(new DateTimeOffset(2021, 02, 03, 12, 34, 56, TimeSpan.Zero)));
        Assert.True(clockService.UtcNow.EqualsExact(new DateTimeOffset(2021, 02, 03, 12, 34, 56, TimeSpan.Zero)));
        Assert.Equal(clockService.Today, new DateOnly(2021, 02, 03));
        Assert.Equal(clockService.UtcToday, new DateOnly(2021, 02, 03));
    }

    [Fact]
    public void ShouldSetupStartOfDayAtOffset()
    {
        var fakeClock = new FakeClock();
        fakeClock.SetTo(2021, 02, 03, offset: TimeSpan.FromHours(6));

        IClock clockService = fakeClock;
        Assert.True(clockService.Now.EqualsExact(new DateTimeOffset(2021, 02, 03, 00, 00, 00, TimeSpan.FromHours(6))));
        Assert.True(clockService.UtcNow.EqualsExact(new DateTimeOffset(2021, 02, 02, 18, 00, 00, TimeSpan.Zero)));
        Assert.Equal(clockService.Today, new DateOnly(2021, 02, 03));
        Assert.Equal(clockService.UtcToday, new DateOnly(2021, 02, 02));
    }
}
