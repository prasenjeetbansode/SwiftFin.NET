using System;
using ProwideCore.Utils;

namespace ProwideCore.Model.Fields;

/// <summary>
/// Abstract base class for strongly-typed SWIFT MT fields.
/// Extends <see cref="Tag"/> to provide typed accessors, component parsing, and formatting.
/// </summary>
public abstract class Field : Tag
{
    protected Field(string name)
    {
        Name = name;
    }

    protected Field(string name, string value) : base(name, value)
    {
    }

    /// <summary>
    /// Converts this typed field to a base Tag instance.
    /// </summary>
    public Tag AsTag() => new(Name, Value);
}
