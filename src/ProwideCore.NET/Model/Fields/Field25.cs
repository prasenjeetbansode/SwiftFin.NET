using System;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 25: Account Identification.
/// Up to 35 characters. Used in MT940, MT950, MT103.
/// </summary>
public class Field25 : Field
{
    public const string TagName = "25";

    public string Account
    {
        get => Value;
        set => Value = value ?? string.Empty;
    }

    public Field25() : base(TagName) { }

    public Field25(string account) : base(TagName, account) { }

    public static Field25 Parse(string value) => new(value);
}
