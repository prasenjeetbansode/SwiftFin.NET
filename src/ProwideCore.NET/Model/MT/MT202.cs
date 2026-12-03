using System;
using ProwideCore.IO;
using ProwideCore.Model.Fields;

namespace ProwideCore.Model.MT;

/// <summary>
/// MT 202: General Financial Institution Transfer.
/// Used to order the movement of funds between financial institutions.
/// </summary>
public class MT202 : AbstractMT
{
    public const string MtType = "202";

    public override string MessageType => MtType;

    public Field20? Field20
    {
        get => GetField(Field20.TagName, Field20.Parse);
        set => SetField(Field20.TagName, value);
    }

    public Field21? Field21
    {
        get => GetField(Field21.TagName, Field21.Parse);
        set => SetField(Field21.TagName, value);
    }

    public Field32A? Field32A
    {
        get => GetField(Field32A.TagName, Field32A.Parse);
        set => SetField(Field32A.TagName, value);
    }

    public Field57A? Field57A
    {
        get => GetField(Field57A.TagName, Field57A.Parse);
        set => SetField(Field57A.TagName, value);
    }

    public Field72? Field72
    {
        get => GetField(Field72.TagName, Field72.Parse);
        set => SetField(Field72.TagName, value);
    }

    public string? Reference => Field20?.Reference;
    public string? RelatedReference => Field21?.Reference;
    public string? Currency => Field32A?.Currency;
    public decimal Amount => Field32A?.Amount ?? 0m;
    public DateTime? ValueDate => Field32A?.Date;

    public MT202() : base() { }

    public MT202(SwiftMessage message) : base(message) { }

    public MT202(string fin) : base(SwiftParser.Parse(fin)) { }

    public static MT202 Parse(string fin)
    {
        var msg = SwiftParser.Parse(fin);
        return new MT202(msg);
    }
}
