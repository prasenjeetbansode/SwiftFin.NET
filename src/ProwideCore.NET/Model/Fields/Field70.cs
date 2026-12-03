using System;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 70: Remittance Information.
/// Narrative information from ordering customer to beneficiary (up to 4 lines of 35 characters).
/// </summary>
public class Field70 : Field
{
    public const string TagName = "70";

    public string Narrative
    {
        get => Value;
        set => Value = value ?? string.Empty;
    }

    public Field70() : base(TagName) { }

    public Field70(string narrative) : base(TagName, narrative) { }

    public static Field70 Parse(string value) => new(value);
}
