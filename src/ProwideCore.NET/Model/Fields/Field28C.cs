using System;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Field 28C: Statement Number / Sequence Number.
/// Format: 5n[/5n] (e.g. "123" or "123/1").
/// </summary>
public class Field28C : Field
{
    public const string TagName = "28C";

    public string StatementNumber
    {
        get
        {
            int slash = Value.IndexOf('/');
            return slash >= 0 ? Value.Substring(0, slash) : Value;
        }
    }

    public string? SequenceNumber
    {
        get
        {
            int slash = Value.IndexOf('/');
            return slash >= 0 ? Value.Substring(slash + 1) : null;
        }
    }

    public Field28C() : base(TagName) { }

    public Field28C(string statementNumber, string? sequenceNumber = null) : base(TagName)
    {
        Value = string.IsNullOrEmpty(sequenceNumber) ? statementNumber : $"{statementNumber}/{sequenceNumber}";
    }

    public static Field28C Parse(string value) => new() { Value = value };
}
