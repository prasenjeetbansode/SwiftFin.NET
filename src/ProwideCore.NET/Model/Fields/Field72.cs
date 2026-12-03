using System;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 72: Sender to Receiver Information.
/// Up to 6 lines of 35 characters containing structured or unstructured instructions.
/// </summary>
public class Field72 : Field
{
    public const string TagName = "72";

    public string Narrative
    {
        get => Value;
        set => Value = value ?? string.Empty;
    }

    public Field72() : base(TagName) { }

    public Field72(string narrative) : base(TagName, narrative) { }

    public static Field72 Parse(string value) => new(value);
}
