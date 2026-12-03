using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ProwideCore.Model;

/// <summary>
/// User Header Block (Block 3).
/// Contains optional user header tags formatted as tag-value pairs (e.g. {108:MUR}{121:UETR}).
/// Example: {3:{108:REF123}{121:eb6305c9-1f7f-49de-a61f-223456789abc}}
/// </summary>
[JsonConverter(typeof(SwiftTagListBlockConverter<SwiftBlock3>))]
public class SwiftBlock3 : SwiftTagListBlock, IEquatable<SwiftBlock3>
{
    public const string TagMur = "108";
    public const string TagUetr = "121";
    public const string TagServiceId = "111";
    public const string TagBankingPriority = "113";
    public const string TagAddresseeInfo = "115";
    public const string TagValidationFlag = "119";

    public override int? BlockNumber => 3;

    public SwiftBlock3() { }

    public SwiftBlock3(IEnumerable<Tag> tags)
    {
        if (tags != null) AddRange(tags);
    }

    /// <summary>
    /// Gets or sets Message User Reference (tag 108).
    /// </summary>
    public string? MUR
    {
        get => GetTagValue(TagMur);
        set => SetTagValue(TagMur, value);
    }

    /// <summary>
    /// Gets or sets Unique End-to-end Transaction Reference (tag 121 / UETR UUID).
    /// </summary>
    public string? UETR
    {
        get => GetTagValue(TagUetr);
        set => SetTagValue(TagUetr, value);
    }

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

    public bool Equals(SwiftBlock3? other)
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

    public override bool Equals(object? obj) => Equals(obj as SwiftBlock3);

    public override int GetHashCode() => Count.GetHashCode();
}
