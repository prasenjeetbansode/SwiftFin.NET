using System;
using System.Text;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 50A: Ordering Customer (Account + BIC).
/// Format: [/34x\r\n]4!a2!a2!c[3!c]
/// </summary>
public class Field50A : Field
{
    public const string TagName = "50A";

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

    public Field50A() : base(TagName) { }

    public Field50A(string bic, string? account = null) : base(TagName)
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

    public Field50A(string rawValue) : base(TagName, rawValue) { }

    public static Field50A Parse(string value) => new(value);
}
