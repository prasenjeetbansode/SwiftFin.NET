using System;
using System.Collections.Generic;
using System.Text;

namespace ProwideCore.Model;

/// <summary>
/// Represents a generic SWIFT tag (field) composed of a name and a value.
/// Example: Name="20", Value="REFERENCE123" corresponds to ":20:REFERENCE123".
/// </summary>
public class Tag : IEquatable<Tag>
{
    private string _name = string.Empty;
    private string _value = string.Empty;

    /// <summary>
    /// Gets or sets the tag name, including numeric tag and optional letter (e.g. "20", "32A", "50K").
    /// </summary>
    public string Name
    {
        get => _name;
        set => _name = value ?? string.Empty;
    }

    /// <summary>
    /// Gets or sets the tag value (may contain multiple lines separated by CRLF or LF).
    /// </summary>
    public string Value
    {
        get => _value;
        set => _value = value ?? string.Empty;
    }

    /// <summary>
    /// Gets the numeric component of the tag name (e.g., 20 for "20", 32 for "32A").
    /// Returns null if name cannot be parsed as a number.
    /// </summary>
    public int? Number
    {
        get
        {
            if (string.IsNullOrEmpty(_name)) return null;
            int len = 0;
            while (len < _name.Length && char.IsDigit(_name[len]))
            {
                len++;
            }
            if (len > 0 && int.TryParse(_name.Substring(0, len), out int num))
            {
                return num;
            }
            return null;
        }
    }

    /// <summary>
    /// Gets the letter option component of the tag name (e.g., 'A' for "32A", 'K' for "50K", null for "20").
    /// </summary>
    public char? LetterOption
    {
        get
        {
            if (string.IsNullOrEmpty(_name)) return null;
            char last = _name[_name.Length - 1];
            if (char.IsLetter(last))
            {
                return last;
            }
            return null;
        }
    }

    /// <summary>
    /// Initializes an empty Tag.
    /// </summary>
    public Tag() { }

    /// <summary>
    /// Initializes a Tag with given name and value.
    /// </summary>
    /// <param name="name">Tag name (e.g. "20", "32A").</param>
    /// <param name="value">Tag content value.</param>
    public Tag(string name, string value)
    {
        Name = name;
        Value = value;
    }

    /// <summary>
    /// Returns the lines in this tag value, split by CRLF or LF.
    /// </summary>
    public string[] Lines => Value.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

    /// <summary>
    /// Returns a line at the given 0-based index, or null if out of range.
    /// </summary>
    public string? GetLine(int index)
    {
        var lines = Lines;
        return (index >= 0 && index < lines.Length) ? lines[index] : null;
    }

    /// <summary>
    /// Returns formatted representation in SWIFT FIN format (e.g. ":20:VALUE").
    /// </summary>
    public string AsFinString()
    {
        if (string.IsNullOrEmpty(Name))
        {
            return Value;
        }
        return $":{Name}:{Value}";
    }

    /// <inheritdoc />
    public override string ToString() => AsFinString();

    /// <inheritdoc />
    public bool Equals(Tag? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return string.Equals(Name, other.Name, StringComparison.Ordinal)
            && string.Equals(Value, other.Value, StringComparison.Ordinal);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as Tag);

    /// <inheritdoc />
    public override int GetHashCode()
    {
#if NETSTANDARD2_0
        unchecked
        {
            int hash = 17;
            hash = hash * 31 + (Name != null ? StringComparer.Ordinal.GetHashCode(Name) : 0);
            hash = hash * 31 + (Value != null ? StringComparer.Ordinal.GetHashCode(Value) : 0);
            return hash;
        }
#else
        return HashCode.Combine(Name, Value);
#endif
    }
}
