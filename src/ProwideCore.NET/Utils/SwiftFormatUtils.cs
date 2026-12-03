using System;
using System.Globalization;

namespace ProwideCore.Utils;

/// <summary>
/// Utility methods for parsing and formatting SWIFT data types (dates, amounts, currencies).
/// In SWIFT FIN:
/// - Decimal separator is comma ','
/// - Dates are typically YYMMDD (6 digits) or YYYYMMDD
/// - Times are typically HHMM (4 digits)
/// </summary>
public static class SwiftFormatUtils
{
    private static readonly CultureInfo SwiftCulture = new("en-US")
    {
        NumberFormat =
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = ""
        }
    };

    /// <summary>
    /// Parses a SWIFT amount string using comma as decimal separator.
    /// Example: "1000,50" -> 1000.50m
    /// </summary>
    public static decimal ParseAmount(string? amountStr)
    {
        if (string.IsNullOrWhiteSpace(amountStr)) return 0m;
        string clean = amountStr!.Trim().Replace(".", ",");
        if (decimal.TryParse(clean, NumberStyles.Any, SwiftCulture, out decimal result))
        {
            return result;
        }
        return 0m;
    }

    /// <summary>
    /// Formats a decimal amount for SWIFT FIN using comma as decimal separator.
    /// Example: 1000.50m -> "1000,50"
    /// </summary>
    public static string FormatAmount(decimal amount, int decimalPlaces = 2)
    {
        string format = decimalPlaces > 0 ? $"F{decimalPlaces}" : "0.##";
        return amount.ToString(format, SwiftCulture);
    }

    /// <summary>
    /// Parses a SWIFT date string in YYMMDD (6 chars) or YYYYMMDD (8 chars) format.
    /// Example: "261130" -> 2026-11-30
    /// </summary>
    public static DateTime? ParseDate(string? dateStr)
    {
        if (string.IsNullOrWhiteSpace(dateStr)) return null;
        string clean = dateStr!.Trim();

        if (clean.Length == 6 && DateTime.TryParseExact(clean, "yyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt6))
        {
            return dt6;
        }
        if (clean.Length == 8 && DateTime.TryParseExact(clean, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt8))
        {
            return dt8;
        }
        return null;
    }

    /// <summary>
    /// Formats a DateTime into 6-character SWIFT YYMMDD format.
    /// Example: 2026-11-30 -> "261130"
    /// </summary>
    public static string FormatDate(DateTime date) => date.ToString("yyMMdd", CultureInfo.InvariantCulture);

    /// <summary>
    /// Formats a DateTime into 8-character SWIFT YYYYMMDD format.
    /// Example: 2026-11-30 -> "20261130"
    /// </summary>
    public static string FormatDateFull(DateTime date) => date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
}
