using System;
using System.Collections.Generic;
using System.Linq;
using ProwideCore.IO;
using ProwideCore.Model.Fields;

namespace ProwideCore.Model.MT;

/// <summary>
/// MT 950: Statement Message.
/// Sent by an account servicing institution to an account owner to convey balance and transaction details.
/// </summary>
public class MT950 : AbstractMT
{
    public const string MtType = "950";

    public override string MessageType => MtType;

    public Field20? Field20
    {
        get => GetField(Field20.TagName, Field20.Parse);
        set => SetField(Field20.TagName, value);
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

    public MT950() : base() { }

    public MT950(SwiftMessage message) : base(message) { }

    public MT950(string fin) : base(SwiftParser.Parse(fin)) { }

    public static MT950 Parse(string fin)
    {
        var msg = SwiftParser.Parse(fin);
        return new MT950(msg);
    }
}
