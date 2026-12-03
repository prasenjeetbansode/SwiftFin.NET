using System;
using ProwideCore.Utils;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 61: Statement Line.
/// Details each transaction line in MT940/MT950 bank statements.
/// Format: 6!n[4!n]2a[1!a]15d1!a3!c16x[//16x]
/// Example: "2611301130CR1000,00NTRFNONREF//CUST123".
/// </summary>
public class Field61 : Field
{
    public const string TagName = "61";

    public DateTime? ValueDate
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

    public string ValueDateString => Value.Length >= 6 ? Value.Substring(0, 6) : string.Empty;

    public Field61() : base(TagName) { }

    public Field61(string rawValue) : base(TagName, rawValue) { }

    public static Field61 Parse(string value) => new(value);
}
