using System;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;

namespace ProwideCore.Model;

/// <summary>
/// International Bank Account Number (IBAN) helper, validator, and formatter (ISO 13616).
/// Validates check digits using ISO 7064 MOD 97-10 algorithm.
/// </summary>
public class IBAN : IEquatable<IBAN>
{
    private static readonly Regex CleanPattern = new(@"[^A-Z0-9]", RegexOptions.Compiled);

    /// <summary>
    /// Clean uppercase electronic IBAN string (no whitespace).
    /// </summary>
    public string ElectronicFormat { get; }

    /// <summary>
    /// Country code (first 2 letters).
    /// </summary>
    public string CountryCode => ElectronicFormat.Length >= 2 ? ElectronicFormat.Substring(0, 2) : string.Empty;

    /// <summary>
    /// Check digits (positions 3-4).
    /// </summary>
    public string CheckDigits => ElectronicFormat.Length >= 4 ? ElectronicFormat.Substring(2, 2) : string.Empty;

    /// <summary>
    /// Basic Bank Account Number (BBAN, positions 5 onwards).
    /// </summary>
    public string BBAN => ElectronicFormat.Length > 4 ? ElectronicFormat.Substring(4) : string.Empty;

    /// <summary>
    /// Human-friendly print format (grouped into blocks of 4 separated by spaces).
    /// </summary>
    public string PrintFormat
    {
        get
        {
            var sb = new StringBuilder();
            for (int i = 0; i < ElectronicFormat.Length; i++)
            {
                if (i > 0 && i % 4 == 0) sb.Append(' ');
                sb.Append(ElectronicFormat[i]);
            }
            return sb.ToString();
        }
    }

    public IBAN(string iban)
    {
        if (string.IsNullOrWhiteSpace(iban)) throw new ArgumentException("IBAN cannot be empty.", nameof(iban));
        string clean = CleanPattern.Replace(iban.ToUpperInvariant(), "");
        if (!IsValid(clean))
        {
            throw new ArgumentException($"Invalid IBAN '{iban}'. Check digits or format failed validation.", nameof(iban));
        }
        ElectronicFormat = clean;
    }

    /// <summary>
    /// Validates whether a given string is a valid IBAN using MOD 97-10.
    /// </summary>
    public static bool IsValid(string? iban)
    {
        if (string.IsNullOrWhiteSpace(iban)) return false;
        string clean = CleanPattern.Replace(iban!.ToUpperInvariant(), "");
        if (clean.Length < 15 || clean.Length > 34) return false;
        if (!char.IsLetter(clean[0]) || !char.IsLetter(clean[1])) return false;
        if (!char.IsDigit(clean[2]) || !char.IsDigit(clean[3])) return false;

        // Move first 4 characters to the end: CountryCode (2) + CheckDigits (2)
        string rearranged = clean.Substring(4) + clean.Substring(0, 4);

        // Convert letters to numbers (A=10, B=11, ..., Z=35)
        var numSb = new StringBuilder();
        foreach (char c in rearranged)
        {
            if (char.IsDigit(c))
            {
                numSb.Append(c);
            }
            else if (char.IsLetter(c))
            {
                numSb.Append(c - 'A' + 10);
            }
            else
            {
                return false;
            }
        }

        // Compute MOD 97 using BigInteger or chunked division
        if (!BigInteger.TryParse(numSb.ToString(), out BigInteger bigInt))
        {
            return false;
        }

        return bigInt % 97 == 1;
    }

    /// <summary>
    /// Attempts to parse an IBAN, returning null if invalid.
    /// </summary>
    public static IBAN? TryParse(string? iban)
    {
        if (!IsValid(iban)) return null;
        try
        {
            return new IBAN(iban!);
        }
        catch
        {
            return null;
        }
    }

    public override string ToString() => ElectronicFormat;

    public bool Equals(IBAN? other)
    {
        if (other is null) return false;
        return string.Equals(ElectronicFormat, other.ElectronicFormat, StringComparison.OrdinalIgnoreCase);
    }

    public override bool Equals(object? obj) => Equals(obj as IBAN);

    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(ElectronicFormat);
}
