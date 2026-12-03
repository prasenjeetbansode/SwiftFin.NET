using System;
using System.Text.Json.Serialization;

namespace ProwideCore.Model;

/// <summary>
/// Abstract base class for Application Header Block (Block 2).
/// Contains message type, priority, and routing information.
/// Implemented by <see cref="SwiftBlock2Input"/> (messages sent to SWIFT) and
/// <see cref="SwiftBlock2Output"/> (messages received from SWIFT).
/// </summary>
[JsonConverter(typeof(SwiftBlock2Converter))]
public abstract class SwiftBlock2 : SwiftValueBlock
{
    public const string PriorityUrgent = "U";
    public const string PriorityNormal = "N";
    public const string PrioritySystem = "S";

    public override int? BlockNumber => 2;

    /// <summary>
    /// Gets or sets the 3-character SWIFT message type (e.g., "103", "202", "940").
    /// </summary>
    public string MessageType { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets message priority: 'U' (Urgent), 'N' (Normal), 'S' (System).
    /// </summary>
    public string MessagePriority { get; set; } = PriorityNormal;

    /// <summary>
    /// Returns true if this is an Input block (message to SWIFT).
    /// </summary>
    public abstract bool IsInput { get; }

    /// <summary>
    /// Returns true if this is an Output block (message from SWIFT).
    /// </summary>
    public abstract bool IsOutput { get; }

    /// <summary>
    /// Factory method to parse block 2 string into either <see cref="SwiftBlock2Input"/> or <see cref="SwiftBlock2Output"/>.
    /// </summary>
    public static SwiftBlock2 Parse(string value, bool lenient = false)
    {
        if (string.IsNullOrEmpty(value)) return new SwiftBlock2Input();

        string val = value.Trim();
        if (val.StartsWith("{2:"))
        {
            val = val.Substring(3);
            if (val.EndsWith("}")) val = val.Substring(0, val.Length - 1);
        }
        else if (val.StartsWith("2:"))
        {
            val = val.Substring(2);
        }

        if (val.StartsWith("I", StringComparison.OrdinalIgnoreCase))
        {
            return new SwiftBlock2Input(val, lenient);
        }
        if (val.StartsWith("O", StringComparison.OrdinalIgnoreCase))
        {
            return new SwiftBlock2Output(val, lenient);
        }

        // Fallback default
        return new SwiftBlock2Input(val, true);
    }
}
