using PsnClient.Internal;

namespace PsnClient.Tests;

public sealed class Iso8601DurationParserTests
{
    [Theory]
    [InlineData("PT0S", 0, 0, 0, 0, 0)]
    [InlineData("PT45S", 0, 0, 0, 45, 0)]
    [InlineData("PT5M", 0, 0, 5, 0, 0)]
    [InlineData("PT145H30M12S", 0, 145, 30, 12, 0)]
    [InlineData("PT276H1M8S", 0, 276, 1, 8, 0)]
    [InlineData("P2DT3H4M5S", 2, 3, 4, 5, 0)]
    [InlineData("PT1M2.5S", 0, 0, 1, 2, 500)]
    [InlineData("P3D", 3, 0, 0, 0, 0)]
    public void TryParse_ValidDurations_ReturnsExpectedTimeSpan(
        string input,
        int days,
        int hours,
        int minutes,
        int seconds,
        int milliseconds)
    {
        var success = Iso8601DurationParser.TryParse(input, out var result);

        var expected = TimeSpan.FromDays(days)
            + TimeSpan.FromHours(hours)
            + TimeSpan.FromMinutes(minutes)
            + TimeSpan.FromSeconds(seconds)
            + TimeSpan.FromMilliseconds(milliseconds);

        Assert.True(success);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("P")]
    [InlineData("PT")]
    [InlineData("P1DT")]
    [InlineData("invalid")]
    [InlineData("145:30:12")]
    public void TryParse_InvalidOrEmptyDurations_ReturnsFalseAndZero(string? input)
    {
        var success = Iso8601DurationParser.TryParse(input, out var result);

        Assert.False(success);
        Assert.Equal(TimeSpan.Zero, result);
        Assert.Equal(TimeSpan.Zero, Iso8601DurationParser.ParseOrZero(input));
    }
}
