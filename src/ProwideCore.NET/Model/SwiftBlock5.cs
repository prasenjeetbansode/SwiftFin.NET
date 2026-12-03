using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ProwideCore.Model;

/// <summary>
/// Trailer Block (Block 5).
/// Contains security, checksum, and delivery monitoring tags (e.g., {CHK:123456789ABC}, {PDE:}, {DLM:}, {TNG:}).
/// Example: {5:{CHK:123456789ABC}}
/// </summary>
[JsonConverter(typeof(SwiftTagListBlockConverter<SwiftBlock5>))]
public class SwiftBlock5 : SwiftTagListBlock, IEquatable<SwiftBlock5>
{
    public const string TagChk = "CHK";
    public const string TagPde = "PDE";
    public const string TagDlm = "DLM";
    public const string TagTng = "TNG";
    public const string TagMrf = "MRF";

    public override int? BlockNumber => 5;

    public SwiftBlock5() { }

    public SwiftBlock5(IEnumerable<Tag> tags)
    {
        if (tags != null) AddRange(tags);
    }

    /// <summary>
    /// Gets or sets Checksum (tag CHK).
    /// </summary>
    public string? Checksum
    {
        get => GetTagValue(TagChk);
        set => SetTagValue(TagChk, value);
    }

    /// <summary>
    /// Gets or sets Possible Duplicate Emission flag (tag PDE).
    /// </summary>
    public bool PossibleDuplicateEmission
    {
        get => ContainsTag(TagPde);
        set
        {
            if (value && !ContainsTag(TagPde)) Add(TagPde, string.Empty);
            else if (!value) RemoveAll(TagPde);
        }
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

    public bool Equals(SwiftBlock5? other)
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

    public override bool Equals(object? obj) => Equals(obj as SwiftBlock5);

    public override int GetHashCode() => Count.GetHashCode();
}
