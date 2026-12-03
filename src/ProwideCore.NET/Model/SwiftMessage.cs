using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using ProwideCore.IO;

namespace ProwideCore.Model;

/// <summary>
/// Root data container representing a parsed SWIFT FIN (MT) message.
/// Composed of the standard five SWIFT blocks plus optional user blocks and unparsed text.
/// </summary>
public class SwiftMessage : IEquatable<SwiftMessage>
{
    /// <summary>
    /// Basic Header Block (Block 1). Mandatory for all FIN messages.
    /// </summary>
    public SwiftBlock1? Block1 { get; set; }

    /// <summary>
    /// Application Header Block (Block 2). Input or Output header.
    /// </summary>
    public SwiftBlock2? Block2 { get; set; }

    /// <summary>
    /// User Header Block (Block 3). Optional, contains tags like :108: (MUR), :121: (UETR).
    /// </summary>
    public SwiftBlock3? Block3 { get; set; }

    /// <summary>
    /// Text Block (Block 4). Contains the message body tags.
    /// </summary>
    public SwiftBlock4? Block4 { get; set; }

    /// <summary>
    /// Trailer Block (Block 5). Contains security and verification tags like :CHK:, :PDE:.
    /// </summary>
    public SwiftBlock5? Block5 { get; set; }

    /// <summary>
    /// Optional user-defined blocks (e.g. {S:...}).
    /// </summary>
    public List<SwiftBlockUser> UserBlocks { get; set; } = new();

    /// <summary>
    /// List of unparsed text fragments preserved from raw message.
    /// </summary>
    public List<string> UnparsedTexts { get; set; } = new();

    /// <summary>
    /// Default constructor.
    /// </summary>
    public SwiftMessage() { }

    /// <summary>
    /// Constructor that optionally initializes default empty standard blocks.
    /// </summary>
    public SwiftMessage(bool initBlocks)
    {
        if (initBlocks)
        {
            Block1 = new SwiftBlock1();
            Block2 = new SwiftBlock2Input();
            Block3 = new SwiftBlock3();
            Block4 = new SwiftBlock4();
            Block5 = new SwiftBlock5();
        }
    }

    /// <summary>
    /// Gets the SWIFT message type (e.g., "103", "202", "940") from Block 2, or null if Block 2 is missing.
    /// </summary>
    [JsonIgnore]
    public string? MessageType => Block2?.MessageType;

    /// <summary>
    /// Returns true if this is an input message (sent to SWIFT).
    /// </summary>
    [JsonIgnore]
    public bool IsInput => Block2?.IsInput ?? false;

    /// <summary>
    /// Returns true if this is an output message (received from SWIFT).
    /// </summary>
    [JsonIgnore]
    public bool IsOutput => Block2?.IsOutput ?? false;

    /// <summary>
    /// Gets sender's BIC / LT address.
    /// For input messages, derived from Block 1. For output messages, derived from Block 2 MIR.
    /// </summary>
    [JsonIgnore]
    public string? Sender
    {
        get
        {
            if (Block2 is SwiftBlock2Output b2out && !string.IsNullOrEmpty(b2out.MIR) && b2out.MIR.Length >= 18)
            {
                // MIR format: 6 date + 12 LT + 4 session + 6 seq
                return b2out.MIR.Substring(6, 12);
            }
            return Block1?.LogicalTerminal;
        }
    }

    /// <summary>
    /// Gets receiver's BIC / LT address.
    /// For input messages, derived from Block 2 ReceiverAddress. For output messages, derived from Block 1.
    /// </summary>
    [JsonIgnore]
    public string? Receiver
    {
        get
        {
            if (Block2 is SwiftBlock2Input b2in)
            {
                return b2in.ReceiverAddress;
            }
            return Block1?.LogicalTerminal;
        }
    }

    /// <summary>
    /// Unique End-to-end Transaction Reference (UETR / Tag 121 in Block 3).
    /// </summary>
    [JsonIgnore]
    public string? UETR
    {
        get => Block3?.UETR;
        set
        {
            Block3 ??= new SwiftBlock3();
            Block3.UETR = value;
        }
    }

    /// <summary>
    /// Message User Reference (MUR / Tag 108 in Block 3).
    /// </summary>
    [JsonIgnore]
    public string? MUR
    {
        get => Block3?.MUR;
        set
        {
            Block3 ??= new SwiftBlock3();
            Block3.MUR = value;
        }
    }

    /// <summary>
    /// Checksum from Block 5 (Tag CHK).
    /// </summary>
    [JsonIgnore]
    public string? Checksum
    {
        get => Block5?.Checksum;
        set
        {
            Block5 ??= new SwiftBlock5();
            Block5.Checksum = value;
        }
    }

    /// <summary>
    /// Possible Duplicate Emission (Tag PDE in Block 5).
    /// </summary>
    [JsonIgnore]
    public bool PossibleDuplicateEmission
    {
        get => Block5?.PossibleDuplicateEmission ?? false;
        set
        {
            Block5 ??= new SwiftBlock5();
            Block5.PossibleDuplicateEmission = value;
        }
    }

    /// <summary>
    /// Returns true if this is an ACK / NAK service message (Service ID 21 or 25).
    /// </summary>
    [JsonIgnore]
    public bool IsAckNak => Block1?.ServiceId == "21" || Block1?.ServiceId == "25";

    /// <summary>
    /// Returns true if this is an acknowledgment (ACK).
    /// </summary>
    [JsonIgnore]
    public bool IsAck => IsAckNak && (Block4?.GetTagByName("451")?.Value == "0");

    /// <summary>
    /// Returns true if this is a negative acknowledgment (NAK).
    /// </summary>
    [JsonIgnore]
    public bool IsNak => IsAckNak && (Block4?.GetTagByName("451")?.Value != "0");

    /// <summary>
    /// Parses a raw FIN message string into a SwiftMessage instance.
    /// </summary>
    public static SwiftMessage Parse(string fin)
    {
        return SwiftParser.Parse(fin);
    }

    /// <summary>
    /// Serializes this message to raw SWIFT FIN format.
    /// </summary>
    public string ToFin()
    {
        return SwiftWriter.WriteMessage(this);
    }

    /// <summary>
    /// Serializes this message to JSON format.
    /// </summary>
    public string ToJson(bool indented = false)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = indented,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        return JsonSerializer.Serialize(this, options);
    }

    /// <summary>
    /// Deserializes a SwiftMessage from JSON.
    /// </summary>
    public static SwiftMessage? FromJson(string json)
    {
        return JsonSerializer.Deserialize<SwiftMessage>(json);
    }

    public override string ToString() => ToFin();

    public bool Equals(SwiftMessage? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Equals(Block1, other.Block1)
            && Equals(Block2, other.Block2)
            && Equals(Block3, other.Block3)
            && Equals(Block4, other.Block4)
            && Equals(Block5, other.Block5);
    }

    public override bool Equals(object? obj) => Equals(obj as SwiftMessage);

    public override int GetHashCode()
    {
#if NETSTANDARD2_0
        unchecked
        {
            int hash = 17;
            hash = hash * 31 + (Block1?.GetHashCode() ?? 0);
            hash = hash * 31 + (Block2?.GetHashCode() ?? 0);
            hash = hash * 31 + (Block4?.GetHashCode() ?? 0);
            return hash;
        }
#else
        return HashCode.Combine(Block1, Block2, Block4);
#endif
    }
}
