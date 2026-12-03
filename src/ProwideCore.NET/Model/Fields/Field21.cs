using System;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 21: Related Reference.
/// Up to 16 characters.
/// </summary>
public class Field21 : Field
{
    public const string TagName = "21";

    public string Reference
    {
        get => Value;
        set => Value = value ?? string.Empty;
    }

    public Field21() : base(TagName) { }

    public Field21(string reference) : base(TagName, reference) { }

    public static Field21 Parse(string value) => new(value);
}
