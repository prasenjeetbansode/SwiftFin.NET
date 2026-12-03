using System;
using ProwideCore.Utils;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 32A: Value Date / Currency / Interbank Settled Amount.
/// Format: 6!n3!a15d (Date YYMMDD + Currency 3 letters + Amount up to 15 digits with comma).
/// Example: "261130USD1000,50" -> Date: 2026-11-30, Currency: "USD", Amount: 1000.50m.
/// </summary>
public class Field32A : Field
{
    public const string TagName = "32A";

    public DateTime? Date
    {
        get
        {
            if (Value.Length >= 6)
            {
                return SwiftFormatUtils.ParseDate(Value.Substring(0, 6));
            }
            return null;
        }
    }

    public string DateString => Value.Length >= 6 ? Value.Substring(0, 6) : string.Empty;

    public string Currency
    {
        get
        {
            if (Value.Length >= 9)
            {
                return Value.Substring(6, 3);
            }
            return string.Empty;
        }
    }

    public decimal Amount
    {
        get
        {
            if (Value.Length > 9)
            {
                return SwiftFormatUtils.ParseAmount(Value.Substring(9));
            }
            return 0m;
        }
    }

    public Field32A() : base(TagName) { }

    public Field32A(DateTime date, string currency, decimal amount) : base(TagName)
    {
        string d = SwiftFormatUtils.FormatDate(date);
        string c = (currency ?? "USD").PadRight(3).Substring(0, 3).ToUpperInvariant();
        string a = SwiftFormatUtils.FormatAmount(amount);
        Value = $"{d}{c}{a}";
    }

    public Field32A(string rawValue) : base(TagName, rawValue) { }

    public static Field32A Parse(string value) => new(value);
}
