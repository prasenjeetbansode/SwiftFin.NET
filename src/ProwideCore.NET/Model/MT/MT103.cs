using System;
using ProwideCore.IO;
using ProwideCore.Model.Fields;

namespace ProwideCore.Model.MT;

/// <summary>
/// MT 103: Single Customer Credit Transfer.
/// Used to convey a payment instruction from ordering customer to beneficiary customer.
/// </summary>
public class MT103 : AbstractMT
{
    public const string MtType = "103";

    public override string MessageType => MtType;

    public Field20? Field20
    {
        get => GetField(Field20.TagName, Field20.Parse);
        set => SetField(Field20.TagName, value);
    }

    public Field23B? Field23B
    {
        get => GetField(Field23B.TagName, Field23B.Parse);
        set => SetField(Field23B.TagName, value);
    }

    public Field32A? Field32A
    {
        get => GetField(Field32A.TagName, Field32A.Parse);
        set => SetField(Field32A.TagName, value);
    }

    public Field33B? Field33B
    {
        get => GetField(Field33B.TagName, Field33B.Parse);
        set => SetField(Field33B.TagName, value);
    }

    public Field50A? Field50A
    {
        get => GetField(Field50A.TagName, Field50A.Parse);
        set => SetField(Field50A.TagName, value);
    }

    public Field50K? Field50K
    {
        get => GetField(Field50K.TagName, Field50K.Parse);
        set => SetField(Field50K.TagName, value);
    }

    public Field57A? Field57A
    {
        get => GetField(Field57A.TagName, Field57A.Parse);
        set => SetField(Field57A.TagName, value);
    }

    public Field59? Field59
    {
        get => GetField(Field59.TagName, Field59.Parse);
        set => SetField(Field59.TagName, value);
    }

    public Field59A? Field59A
    {
        get => GetField(Field59A.TagName, Field59A.Parse);
        set => SetField(Field59A.TagName, value);
    }

    public Field70? Field70
    {
        get => GetField(Field70.TagName, Field70.Parse);
        set => SetField(Field70.TagName, value);
    }

    public Field71A? Field71A
    {
        get => GetField(Field71A.TagName, Field71A.Parse);
        set => SetField(Field71A.TagName, value);
    }

    public Field72? Field72
    {
        get => GetField(Field72.TagName, Field72.Parse);
        set => SetField(Field72.TagName, value);
    }

    /// <summary>
    /// Transaction Reference Number (Field 20).
    /// </summary>
    public string? Reference => Field20?.Reference;

    /// <summary>
    /// Currency of the payment (Field 32A).
    /// </summary>
    public string? Currency => Field32A?.Currency;

    /// <summary>
    /// Interbank Settled Amount (Field 32A).
    /// </summary>
    public decimal Amount => Field32A?.Amount ?? 0m;

    /// <summary>
    /// Value Date of the payment (Field 32A).
    /// </summary>
    public DateTime? ValueDate => Field32A?.Date;

    public MT103() : base() { }

    public MT103(SwiftMessage message) : base(message) { }

    public MT103(string fin) : base(SwiftParser.Parse(fin)) { }

    /// <summary>
    /// Parses a raw FIN string into an MT103 instance.
    /// </summary>
    public static MT103 Parse(string fin)
    {
        var msg = SwiftParser.Parse(fin);
        return new MT103(msg);
    }
}
