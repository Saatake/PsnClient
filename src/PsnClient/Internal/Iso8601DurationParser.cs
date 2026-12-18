using System.Globalization;
using System.Text.RegularExpressions;

namespace PsnClient.Internal;

internal static partial class Iso8601DurationParser
{
    [GeneratedRegex(
        @"^P(?:(?<days>\d+)D)?(?:T(?=\d)(?:(?<hours>\d+)H)?(?:(?<minutes>\d+)M)?(?:(?<seconds>\d+(?:\.\d+)?)S)?)?$",
        RegexOptions.CultureInvariant)]
    private static partial Regex DurationRegex();

    public static bool TryParse(string? input, out TimeSpan result)
    {
        result = TimeSpan.Zero;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var match = DurationRegex().Match(input.Trim());
        if (!match.Success)
        {
            return false;
        }

        var hasComponent =
            match.Groups["days"].Success ||
            match.Groups["hours"].Success ||
            match.Groups["minutes"].Success ||
            match.Groups["seconds"].Success;

        if (!hasComponent)
        {
            return false;
        }

        try
        {
            var days = match.Groups["days"].Success
                ? double.Parse(match.Groups["days"].Value, CultureInfo.InvariantCulture)
                : 0;
            var hours = match.Groups["hours"].Success
                ? double.Parse(match.Groups["hours"].Value, CultureInfo.InvariantCulture)
                : 0;
            var minutes = match.Groups["minutes"].Success
                ? double.Parse(match.Groups["minutes"].Value, CultureInfo.InvariantCulture)
                : 0;
            var seconds = match.Groups["seconds"].Success
                ? double.Parse(match.Groups["seconds"].Value, CultureInfo.InvariantCulture)
                : 0;

            result = TimeSpan.FromDays(days)
                + TimeSpan.FromHours(hours)
                + TimeSpan.FromMinutes(minutes)
                + TimeSpan.FromSeconds(seconds);

            return true;
        }
        catch (OverflowException)
        {
            result = TimeSpan.Zero;
            return false;
        }
    }

    public static TimeSpan ParseOrZero(string? input) =>
        TryParse(input, out var duration) ? duration : TimeSpan.Zero;
}
