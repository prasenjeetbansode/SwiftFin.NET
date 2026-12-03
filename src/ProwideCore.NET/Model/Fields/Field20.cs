using System;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 20: Transaction Reference Number.
/// Mandatory field in category 1, 2, 9 messages (e.g. MT103, MT202, MT940).
/// Up to 16 characters.
/// </summary>
public class Field20 : Field
{
    public const string TagName = "20";

    public string Reference
    {
        get => Value;
        set => Value = value ?? string.Empty;
    }

    public Field20() : base(TagName) { }

    public Field20(string reference) : base(TagName, reference) { }

    public static Field20 Parse(string value) => new(value);
}
