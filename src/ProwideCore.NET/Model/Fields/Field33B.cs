using System;
using ProwideCore.Utils;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 33B: Currency / Instructed Amount.
/// Format: 3!a15d (Currency 3 letters + Amount with comma).
/// Example: "EUR5000,00".
/// </summary>
public class Field33B : Field
{
    public const string TagName = "33B";

    public string Currency
    {
        get
        {
            if (Value.Length >= 3)
            {
                return Value.Substring(0, 3);
            }
            return string.Empty;
        }
    }

    public decimal Amount
    {
        get
        {
            if (Value.Length > 3)
            {
                return SwiftFormatUtils.ParseAmount(Value.Substring(3));
            }
            return 0m;
        }
    }

    public Field33B() : base(TagName) { }

    public Field33B(string currency, decimal amount) : base(TagName)
    {
        string c = (currency ?? "USD").PadRight(3).Substring(0, 3).ToUpperInvariant();
        string a = SwiftFormatUtils.FormatAmount(amount);
        Value = $"{c}{a}";
    }

    public Field33B(string rawValue) : base(TagName, rawValue) { }

    public static Field33B Parse(string value) => new(value);
}
