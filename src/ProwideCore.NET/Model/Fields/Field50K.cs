using System;
using System.Collections.Generic;
using System.Text;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 50K: Ordering Customer (Account + Name &amp; Address).
/// Format: [/34x\r\n]4*35x (Account followed by up to 4 lines of name and address).
/// </summary>
public class Field50K : Field
{
    public const string TagName = "50K";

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

    public string NameAndAddress
    {
        get
        {
            var lines = Lines;
            int start = (lines.Length > 0 && lines[0].StartsWith("/")) ? 1 : 0;
            if (start >= lines.Length) return string.Empty;
            return string.Join("\r\n", lines, start, lines.Length - start);
        }
    }

    public Field50K() : base(TagName) { }

    public Field50K(string nameAndAddress, string? account = null) : base(TagName)
    {
        if (!string.IsNullOrEmpty(account))
        {
            Value = $"/{account}\r\n{nameAndAddress}";
        }
        else
        {
            Value = nameAndAddress ?? string.Empty;
        }
    }

    public Field50K(string rawValue) : base(TagName, rawValue) { }

    public static Field50K Parse(string value) => new(value);
}
