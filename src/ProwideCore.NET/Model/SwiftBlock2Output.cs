using System;
using System.Text;

namespace ProwideCore.Model;

/// <summary>
/// Application Header Block (Block 2) for Output messages (messages received from SWIFT network).
/// Format: O[MT][Input Time 4 chars][MIR 28 chars][Output Date 6 chars][Output Time 4 chars][Priority 1 char]
/// Example: O1031200950522BANKBEBBAXXX22221234569505221200N
/// </summary>
public class SwiftBlock2Output : SwiftBlock2, IEquatable<SwiftBlock2Output>
{
    public override bool IsInput => false;
    public override bool IsOutput => true;

    /// <summary>
    /// Input Time (4 digits HHMM) when message entered the network.
    /// </summary>
    public string InputTime { get; set; } = string.Empty;

    /// <summary>
    /// Message Input Reference (28 characters).
    /// Date (6) + Sender BIC/LT (12) + Session (4) + Sequence (6).
    /// </summary>
    public string MIR { get; set; } = string.Empty;

    /// <summary>
    /// Output Date (6 digits YYMMDD).
    /// </summary>
    public string OutputDate { get; set; } = string.Empty;

    /// <summary>
    /// Output Time (4 digits HHMM).
    /// </summary>
    public string OutputTime { get; set; } = string.Empty;

    public SwiftBlock2Output() { }

    public SwiftBlock2Output(string value, bool lenient = false)
    {
        SetValue(value, lenient);
    }

    public override string Value
    {
        get
        {
            var sb = new StringBuilder();
            sb.Append('O');
            sb.Append(MessageType.PadRight(3, '0').Substring(0, 3));
            sb.Append(InputTime.PadRight(4, '0').Substring(0, 4));
            sb.Append(MIR.PadRight(28, 'X').Substring(0, 28));
            sb.Append(OutputDate.PadRight(6, '0').Substring(0, 6));
            sb.Append(OutputTime.PadRight(4, '0').Substring(0, 4));
            sb.Append(string.IsNullOrEmpty(MessagePriority) ? PriorityNormal : MessagePriority);
            return sb.ToString();
        }
        set => SetValue(value, true);
    }

    public void SetValue(string value, bool lenient)
    {
        if (string.IsNullOrEmpty(value))
        {
            Clear();
            return;
        }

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

        if (val.StartsWith("O", StringComparison.OrdinalIgnoreCase))
        {
            val = val.Substring(1);
        }

        int offset = 0;
        int len = val.Length;

        if (offset < len)
        {
            MessageType = GetValuePart(val, offset, 3);
            offset += 3;
        }
        if (offset < len)
        {
            InputTime = GetValuePart(val, offset, 4);
            offset += 4;
        }
        if (offset < len)
        {
            MIR = GetValuePart(val, offset, 28);
            offset += 28;
        }
        if (offset < len)
        {
            OutputDate = GetValuePart(val, offset, 6);
            offset += 6;
        }
        if (offset < len)
        {
            OutputTime = GetValuePart(val, offset, 4);
            offset += 4;
        }
        if (offset < len)
        {
            MessagePriority = GetValuePart(val, offset, 1);
        }
    }

    public override void Clear()
    {
        MessageType = string.Empty;
        InputTime = string.Empty;
        MIR = string.Empty;
        OutputDate = string.Empty;
        OutputTime = string.Empty;
        MessagePriority = PriorityNormal;
    }

    public bool Equals(SwiftBlock2Output? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return string.Equals(MessageType, other.MessageType, StringComparison.Ordinal)
            && string.Equals(InputTime, other.InputTime, StringComparison.Ordinal)
            && string.Equals(MIR, other.MIR, StringComparison.Ordinal)
            && string.Equals(OutputDate, other.OutputDate, StringComparison.Ordinal)
            && string.Equals(OutputTime, other.OutputTime, StringComparison.Ordinal)
            && string.Equals(MessagePriority, other.MessagePriority, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj) => Equals(obj as SwiftBlock2Output);

    public override int GetHashCode()
    {
#if NETSTANDARD2_0
        unchecked
        {
            int hash = 17;
            hash = hash * 31 + (MessageType?.GetHashCode() ?? 0);
            hash = hash * 31 + (MIR?.GetHashCode() ?? 0);
            return hash;
        }
#else
        return HashCode.Combine(MessageType, MIR);
#endif
    }
}
