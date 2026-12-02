using System.Text.RegularExpressions;

namespace Takwene.Application.Common;

/// <summary>
/// ISRC: CC-XXX-YY-NNNNN → 2-letter country, 3 alphanumeric registrant, 2-digit year, 5-digit designation.
/// Stored normalised (uppercase, no hyphens), e.g. "EGA012400001".
/// </summary>
public static partial class Isrc
{
    public static string Normalize(string? raw) =>
        (raw ?? string.Empty).Replace("-", string.Empty).Trim().ToUpperInvariant();

    public static bool IsValid(string? raw) => IsrcRegex().IsMatch(Normalize(raw));

    [GeneratedRegex("^[A-Z]{2}[A-Z0-9]{3}[0-9]{7}$")]
    private static partial Regex IsrcRegex();
}
