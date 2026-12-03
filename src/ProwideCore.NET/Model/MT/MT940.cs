using System;
using System.Collections.Generic;
using System.Linq;
using ProwideCore.IO;
using ProwideCore.Model.Fields;

namespace ProwideCore.Model.MT;

/// <summary>
/// MT 940: Customer Statement Message.
/// Conveys balance and transaction details of an account to an account owner.
/// </summary>
public class MT940 : AbstractMT
{
    public const string MtType = "940";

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

    public Field25? Field25
    {
        get => GetField(Field25.TagName, Field25.Parse);
        set => SetField(Field25.TagName, value);
    }

    public Field28C? Field28C
    {
        get => GetField(Field28C.TagName, Field28C.Parse);
        set => SetField(Field28C.TagName, value);
    }

    public Field60F? Field60F
    {
        get => GetField(Field60F.TagName, Field60F.Parse);
        set => SetField(Field60F.TagName, value);
    }

    public Field62F? Field62F
    {
        get => GetField(Field62F.TagName, Field62F.Parse);
        set => SetField(Field62F.TagName, value);
    }

    /// <summary>
    /// Gets all statement lines (Field 61) in this statement message.
    /// </summary>
    public List<Field61> StatementLines
    {
        get
        {
            var b4 = SwiftMessage.Block4;
            if (b4 == null) return new List<Field61>();
            return b4.GetTagsByName(Field61.TagName).Select(t => new Field61(t.Value)).ToList();
        }
    }

    public string? Reference => Field20?.Reference;
    public string? Account => Field25?.Account;
    public decimal OpeningBalance => Field60F?.Amount ?? 0m;
    public decimal ClosingBalance => Field62F?.Amount ?? 0m;

    public MT940() : base() { }

    public MT940(SwiftMessage message) : base(message) { }

    public MT940(string fin) : base(SwiftParser.Parse(fin)) { }

    public static MT940 Parse(string fin)
    {
        var msg = SwiftParser.Parse(fin);
        return new MT940(msg);
    }
}
