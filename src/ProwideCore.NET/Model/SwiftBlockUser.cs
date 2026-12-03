using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ProwideCore.Model;

/// <summary>
/// User Defined Block (e.g. Block S or Block U).
/// Format: {S:{T01:value}{T02:value}}
/// </summary>
[JsonConverter(typeof(SwiftTagListBlockConverter<SwiftBlockUser>))]
public class SwiftBlockUser : SwiftTagListBlock
{
    private string _name = "S";

    public override int? BlockNumber => null;

    public override string BlockName
    {
        get => _name;
    }

    public SwiftBlockUser() { }

    public SwiftBlockUser(string name)
    {
        _name = string.IsNullOrEmpty(name) ? "S" : name;
    }

    public SwiftBlockUser(string name, IEnumerable<Tag> tags) : this(name)
    {
        if (tags != null) AddRange(tags);
    }
}
