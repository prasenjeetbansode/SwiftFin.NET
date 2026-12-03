using System;
using ProwideCore.IO;
using ProwideCore.Model.Fields;

namespace ProwideCore.Model.MT;

/// <summary>
/// Abstract base class for specific typed MT messages (e.g. MT103, MT202, MT940).
/// Wraps an internal <see cref="SwiftMessage"/> container and exposes typed, convenient accessors.
/// </summary>
public abstract class AbstractMT
{
    private SwiftMessage _message;

    /// <summary>
    /// Gets the underlying SwiftMessage object.
    /// </summary>
    public SwiftMessage SwiftMessage => _message;

    /// <summary>
    /// Gets the 3-digit message type (e.g. "103", "202", "940").
    /// </summary>
    public abstract string MessageType { get; }

    /// <summary>
    /// Sender's BIC or logical terminal.
    /// </summary>
    public string? Sender => _message.Sender;

    /// <summary>
    /// Receiver's BIC or logical terminal.
    /// </summary>
    public string? Receiver => _message.Receiver;

    /// <summary>
    /// Unique End-to-end Transaction Reference (UETR / Tag 121 in Block 3).
    /// </summary>
    public string? UETR
    {
        get => _message.UETR;
        set => _message.UETR = value;
    }

    /// <summary>
    /// Message User Reference (MUR / Tag 108 in Block 3).
    /// </summary>
    public string? MUR
    {
        get => _message.MUR;
        set => _message.MUR = value;
    }

    protected AbstractMT()
    {
        _message = new SwiftMessage(true);
        if (_message.Block2 is SwiftBlock2Input b2)
        {
            b2.MessageType = MessageType;
        }
    }

    protected AbstractMT(SwiftMessage message)
    {
        _message = message ?? throw new ArgumentNullException(nameof(message));
    }

    /// <summary>
    /// Serializes this MT message to raw SWIFT FIN format.
    /// </summary>
    public string ToFin() => _message.ToFin();

    /// <summary>
    /// Serializes this MT message to JSON.
    /// </summary>
    public string ToJson(bool indented = false) => _message.ToJson(indented);

    /// <summary>
    /// Returns the raw FIN message text.
    /// </summary>
    public override string ToString() => ToFin();

    /// <summary>
    /// Helper to get or create Block 4.
    /// </summary>
    protected SwiftBlock4 EnsureBlock4()
    {
        _message.Block4 ??= new SwiftBlock4();
        return _message.Block4;
    }

    /// <summary>
    /// Helper to retrieve typed field from Block 4.
    /// </summary>
    protected T? GetField<T>(string tagName, Func<string, T> factory) where T : Field
    {
        var tag = _message.Block4?.GetTagByName(tagName);
        if (tag == null) return null;
        if (tag is T typed) return typed;
        return factory(tag.Value);
    }

    /// <summary>
    /// Helper to set or remove typed field in Block 4.
    /// </summary>
    protected void SetField(string tagName, Field? field)
    {
        var b4 = EnsureBlock4();
        if (field == null)
        {
            b4.RemoveAll(tagName);
        }
        else
        {
            var existing = b4.GetTagByName(tagName);
            if (existing != null)
            {
                existing.Value = field.Value;
            }
            else
            {
                b4.Add(field);
            }
        }
    }
}
