using System;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 71A: Details of Charges.
/// Values:
/// - "BEN": Beneficiary pays all charges
/// - "OUR": Ordering customer pays all charges
/// - "SHA": Shared charges
/// </summary>
public class Field71A : Field
{
    public const string TagName = "71A";

    public const string ChargesBeneficiary = "BEN";
    public const string ChargesOur = "OUR";
    public const string ChargesShared = "SHA";

    public string Details
    {
        get => Value;
        set => Value = value ?? string.Empty;
    }

    public Field71A() : base(TagName) { }

    public Field71A(string details) : base(TagName, details) { }

    public static Field71A Parse(string value) => new(value);
}
