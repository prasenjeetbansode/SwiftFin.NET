using System;

namespace ProwideCore.Model;

/// <summary>
/// Base class for SWIFT blocks that contain a single continuous fixed-position string value (Block 1 and Block 2).
/// </summary>
public abstract class SwiftValueBlock : SwiftBlock
{
    /// <summary>
    /// Gets or sets the raw block value string.
    /// </summary>
    public abstract string Value { get; set; }

    /// <inheritdoc />
    public override bool IsEmpty => string.IsNullOrEmpty(Value);

    /// <summary>
    /// Helper to safely extract a substring fragment.
    /// </summary>
    protected static string GetValuePart(string source, int offset, int length)
    {
        if (source == null || offset >= source.Length) return string.Empty;
        if (offset + length > source.Length)
        {
            return source.Substring(offset);
        }
        return source.Substring(offset, length);
    }

    /// <summary>
    /// Helper to safely extract remaining string from offset.
    /// </summary>
    protected static string GetValuePart(string source, int offset)
    {
        if (source == null || offset >= source.Length) return string.Empty;
        return source.Substring(offset);
    }
}
