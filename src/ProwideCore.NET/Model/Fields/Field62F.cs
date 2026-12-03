using System;
using ProwideCore.Utils;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 62F: Closing Balance.
/// Format: 1!a6!n3!a15d (D/C Mark 'C'/'D' + Date YYMMDD + Currency 3 letters + Amount).
/// Example: "C261130USD55000,00".
/// </summary>
public class Field62F : Field
{
    public const string TagName = "62F";

    public string DebitCreditMark => Value.Length >= 1 ? Value.Substring(0, 1) : "C";

    public bool IsCredit => string.Equals(DebitCreditMark, "C", StringComparison.OrdinalIgnoreCase);

    public bool IsDebit => string.Equals(DebitCreditMark, "D", StringComparison.OrdinalIgnoreCase);

    public DateTime? Date
    {
        get
        {
            if (Value.Length >= 7)
            {
                return SwiftFormatUtils.ParseDate(Value.Substring(1, 6));
            }
            return null;
        }
    }

    public string Currency => Value.Length >= 10 ? Value.Substring(7, 3) : string.Empty;

    public decimal Amount
    {
        get
        {
            if (Value.Length > 10)
            {
                return SwiftFormatUtils.ParseAmount(Value.Substring(10));
            }
            return 0m;
        }
    }

    public Field62F() : base(TagName) { }

    public Field62F(bool isCredit, DateTime date, string currency, decimal amount) : base(TagName)
    {
        string dc = isCredit ? "C" : "D";
        string d = SwiftFormatUtils.FormatDate(date);
        string c = (currency ?? "USD").PadRight(3).Substring(0, 3).ToUpperInvariant();
        string a = SwiftFormatUtils.FormatAmount(amount);
        Value = $"{dc}{d}{c}{a}";
    }

    public Field62F(string rawValue) : base(TagName, rawValue) { }

    public static Field62F Parse(string value) => new(value);
}
