using System;
using System.Text;

namespace ProwideCore.Model;

/// <summary>
/// Application Header Block (Block 2) for Input messages (messages to SWIFT network).
/// Format: I[MT][Receiver Address 12 chars][Priority 1 char][Delivery Monitoring 1 char (optional)][Obsolescence Period 3 chars (optional)]
/// Example: I103BANKBEBBAXXXN or I103BANKBEBBAXXXN1020
/// </summary>
public class SwiftBlock2Input : SwiftBlock2, IEquatable<SwiftBlock2Input>
{
    public override bool IsInput => true;
    public override bool IsOutput => false;

    /// <summary>
    /// Receiver's logical terminal address (12 characters, typically with 'X' in position 9).
    /// </summary>
    public string ReceiverAddress { get; set; } = string.Empty;

    /// <summary>
    /// Delivery Monitoring option ('1' = Non-Delivery Warning, '2' = Delivery Notification, '3' = Both). Optional.
    /// </summary>
    public string? DeliveryMonitoring { get; set; }

    /// <summary>
    /// Obsolescence period (3 digits in units of 5 minutes). Optional.
    /// </summary>
    public string? ObsolescencePeriod { get; set; }

    public SwiftBlock2Input() { }

    public SwiftBlock2Input(string messageType, string receiverAddress, string priority = PriorityNormal)
    {
        MessageType = messageType ?? string.Empty;
        ReceiverAddress = receiverAddress ?? string.Empty;
        MessagePriority = priority ?? PriorityNormal;
    }

    public SwiftBlock2Input(string value, bool lenient = false)
    {
        SetValue(value, lenient);
    }

    public override string Value
    {
        get
        {
            var sb = new StringBuilder();
            sb.Append('I');
            sb.Append(MessageType.PadRight(3, '0').Substring(0, 3));

            string recv = ReceiverAddress ?? string.Empty;
            if (recv.Length < 12)
            {
                recv = recv.PadRight(12, 'X');
            }
            sb.Append(recv.Substring(0, Math.Min(12, recv.Length)));

            sb.Append(string.IsNullOrEmpty(MessagePriority) ? PriorityNormal : MessagePriority);

            if (!string.IsNullOrEmpty(DeliveryMonitoring))
            {
                sb.Append(DeliveryMonitoring);
            }
            if (!string.IsNullOrEmpty(ObsolescencePeriod))
            {
                sb.Append(ObsolescencePeriod);
            }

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

        if (val.StartsWith("I", StringComparison.OrdinalIgnoreCase))
        {
            val = val.Substring(1);
        }

        int offset = 0;
        int len = val.Length;

        if (!lenient && len < 16)
        {
            throw new ArgumentException($"Block 2 Input value '{value}' has invalid length {len}. Expected at least 16 characters.", nameof(value));
        }

        if (offset < len)
        {
            MessageType = GetValuePart(val, offset, 3);
            offset += 3;
        }
        if (offset < len)
        {
            ReceiverAddress = GetValuePart(val, offset, 12);
            offset += 12;
        }
        if (offset < len)
        {
            MessagePriority = GetValuePart(val, offset, 1);
            offset += 1;
        }
        if (offset < len)
        {
            DeliveryMonitoring = GetValuePart(val, offset, 1);
            offset += 1;
        }
        if (offset < len)
        {
            ObsolescencePeriod = lenient ? GetValuePart(val, offset) : GetValuePart(val, offset, 3);
        }
    }

    public override void Clear()
    {
        MessageType = string.Empty;
        ReceiverAddress = string.Empty;
        MessagePriority = PriorityNormal;
        DeliveryMonitoring = null;
        ObsolescencePeriod = null;
    }

    public bool Equals(SwiftBlock2Input? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return string.Equals(MessageType, other.MessageType, StringComparison.Ordinal)
            && string.Equals(ReceiverAddress, other.ReceiverAddress, StringComparison.Ordinal)
            && string.Equals(MessagePriority, other.MessagePriority, StringComparison.Ordinal)
            && string.Equals(DeliveryMonitoring, other.DeliveryMonitoring, StringComparison.Ordinal)
            && string.Equals(ObsolescencePeriod, other.ObsolescencePeriod, StringComparison.Ordinal);
    }

    public override bool Equals(object? obj) => Equals(obj as SwiftBlock2Input);

    public override int GetHashCode()
    {
#if NETSTANDARD2_0
        unchecked
        {
            int hash = 17;
            hash = hash * 31 + (MessageType?.GetHashCode() ?? 0);
            hash = hash * 31 + (ReceiverAddress?.GetHashCode() ?? 0);
            hash = hash * 31 + (MessagePriority?.GetHashCode() ?? 0);
            return hash;
        }
#else
        return HashCode.Combine(MessageType, ReceiverAddress, MessagePriority);
#endif
    }
}
