using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ProwideCore.Model;

/// <summary>
/// Text Block (Block 4).
/// Contains the main financial content of the SWIFT message (e.g. :20:, :32A:, :50K:, :59:, :71A:).
/// Example:
/// {4:
/// :20:123456
/// :32A:261130USD1000,00
/// -}
/// </summary>
[JsonConverter(typeof(SwiftTagListBlockConverter<SwiftBlock4>))]
public class SwiftBlock4 : SwiftTagListBlock, IEquatable<SwiftBlock4>
{
    public override int? BlockNumber => 4;

    public SwiftBlock4() { }

    public SwiftBlock4(IEnumerable<Tag> tags)
    {
        if (tags != null) AddRange(tags);
    }

    /// <summary>
    /// Gets the first tag matching the given field tag name (e.g. "20", "32A").
    /// </summary>
    public Tag? GetField(string name) => GetTagByName(name);

    /// <summary>
    /// Gets the value of the tag matching the given name.
    /// </summary>
    public string? GetFieldValue(string name) => GetTagValue(name);

    /// <summary>
    /// Sets tag value or removes tag if value is null.
    /// </summary>
    public void SetTagValue(string name, string? value)
    {
        var tag = GetTagByName(name);
        if (value == null)
        {
            if (tag != null) Remove(tag);
        }
        else
        {
            if (tag != null)
            {
                tag.Value = value;
            }
            else
            {
                Add(name, value);
            }
        }
    }

    public bool Equals(SwiftBlock4? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (Count != other.Count) return false;
        for (int i = 0; i < Count; i++)
        {
            if (!this[i].Equals(other[i])) return false;
        }
        return true;
    }

    public override bool Equals(object? obj) => Equals(obj as SwiftBlock4);

    public override int GetHashCode() => Count.GetHashCode();
}
