using System;
using System.Text.RegularExpressions;

namespace ProwideCore.Model;

/// <summary>
/// Business Identifier Code (BIC / SWIFT code) helper and validator (ISO 9362).
/// Composed of:
/// - Institution Code (4 letters)
/// - Country Code (2 letters)
/// - Location Code (2 alphanumeric)
/// - Branch Code (3 alphanumeric, optional, defaults to "XXX")
/// </summary>
public class BIC : IEquatable<BIC>
{
    private static readonly Regex BicPattern = new(@"^[A-Z]{4}[A-Z]{2}[A-Z0-9]{2}([A-Z0-9]{3})?$", RegexOptions.Compiled);

    /// <summary>
    /// Full normalized BIC string (uppercase, 8 or 11 characters).
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Institution Code (positions 1-4).
    /// </summary>
    public string Institution => Code.Length >= 4 ? Code.Substring(0, 4) : string.Empty;

    /// <summary>
    /// Country Code (positions 5-6).
    /// </summary>
    public string Country => Code.Length >= 6 ? Code.Substring(4, 2) : string.Empty;

    /// <summary>
    /// Location Code (positions 7-8).
    /// </summary>
    public string Location => Code.Length >= 8 ? Code.Substring(6, 2) : string.Empty;

    /// <summary>
    /// Branch Code (positions 9-11). Defaults to "XXX" for 8-character BICs.
    /// </summary>
    public string Branch => Code.Length == 11 ? Code.Substring(8, 3) : "XXX";

    /// <summary>
    /// Returns 11-character full representation (appending "XXX" if 8 characters).
    /// </summary>
    public string FullCode => Code.Length == 8 ? Code + "XXX" : Code;

    public BIC(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("BIC code cannot be empty.", nameof(code));
        string clean = code.Trim().ToUpperInvariant();
        if (!IsValid(clean))
        {
            throw new ArgumentException($"Invalid BIC code '{code}'. Expected 8 or 11 alphanumeric characters.", nameof(code));
        }
        Code = clean;
    }

    /// <summary>
    /// Validates whether a given string is a syntactically valid BIC.
    /// </summary>
    public static bool IsValid(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return false;
        string clean = code!.Trim().ToUpperInvariant();
        return BicPattern.IsMatch(clean);
    }

    /// <summary>
    /// Attempts to parse a BIC code, returning null if invalid.
    /// </summary>
    public static BIC? TryParse(string? code)
    {
        if (!IsValid(code)) return null;
        try
        {
            return new BIC(code!);
        }
        catch
        {
            return null;
        }
    }

    public override string ToString() => Code;

    public bool Equals(BIC? other)
    {
        if (other is null) return false;
        return string.Equals(FullCode, other.FullCode, StringComparison.OrdinalIgnoreCase);
    }

    public override bool Equals(object? obj) => Equals(obj as BIC);

    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(FullCode);
}
