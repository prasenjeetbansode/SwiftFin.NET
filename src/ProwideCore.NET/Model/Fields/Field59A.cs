using System;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 59A: Beneficiary Customer (Account + BIC).
/// Format: [/34x\r\n]4!a2!a2!c[3!c]
/// </summary>
public class Field59A : Field
{
    public const string TagName = "59A";

    public string? Account
    {
        get
        {
            var lines = Lines;
            if (lines.Length > 0 && lines[0].StartsWith("/"))
            {
                return lines[0].Substring(1);
            }
            return null;
        }
    }

    public string BIC
    {
        get
        {
            var lines = Lines;
            if (lines.Length > 0 && lines[0].StartsWith("/"))
            {
                return lines.Length > 1 ? lines[1].Trim() : string.Empty;
            }
            return lines.Length > 0 ? lines[0].Trim() : string.Empty;
        }
    }

    public Field59A() : base(TagName) { }

    public Field59A(string bic, string? account = null) : base(TagName)
    {
        if (!string.IsNullOrEmpty(account))
        {
            Value = $"/{account}\r\n{bic}";
        }
        else
        {
            Value = bic ?? string.Empty;
        }
    }

    public Field59A(string rawValue) : base(TagName, rawValue) { }

    public static Field59A Parse(string value) => new(value);
}
