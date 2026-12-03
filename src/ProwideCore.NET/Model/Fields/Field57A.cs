using System;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 57A: Account With Institution (Account + BIC).
/// Format: [/34x\r\n]4!a2!a2!c[3!c]
/// </summary>
public class Field57A : Field
{
    public const string TagName = "57A";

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

    public Field57A() : base(TagName) { }

    public Field57A(string bic, string? account = null) : base(TagName)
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

    public Field57A(string rawValue) : base(TagName, rawValue) { }

    public static Field57A Parse(string value) => new(value);
}
