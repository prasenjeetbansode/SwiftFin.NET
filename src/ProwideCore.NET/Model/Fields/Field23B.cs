using System;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 23B: Bank Operation Code (4 uppercase characters).
/// Standard values in MT103: CRED, CRTS, SPAY, SPRI, SSTD.
/// </summary>
public class Field23B : Field
{
    public const string TagName = "23B";

    public string Code
    {
        get => Value;
        set => Value = value ?? string.Empty;
    }

    public Field23B() : base(TagName) { }

    public Field23B(string code) : base(TagName, code) { }

    public static Field23B Parse(string value) => new(value);
}
