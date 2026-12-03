using System;
using System.Text;

namespace ProwideCore.Model;

/// <summary>
/// Basic Header Block (Block 1).
/// Identifies the sender of the message and provides basic tracking information.
/// Mandatory for all SWIFT messages.
/// Example: {1:F01BANKBEBBAXXX2222123456}
/// </summary>
public class SwiftBlock1 : SwiftValueBlock, IEquatable<SwiftBlock1>
{
    public const string ApplicationIdFin = "F";
    public const string ApplicationIdGpa = "A";
    public const string ApplicationIdLogins = "L";

    public const string ServiceIdFin = "01";
    public const string ServiceIdAckNak = "21";

    public override int? BlockNumber => 1;

    /// <summary>
    /// Application ID (1 character). Typically 'F' for FIN messages.
    /// </summary>
    public string ApplicationId { get; set; } = ApplicationIdFin;

    /// <summary>
    /// Service ID (2 characters). Typically '01' for standard user-to-user FIN messages.
    /// </summary>
    public string ServiceId { get; set; } = ServiceIdFin;

    /// <summary>
    /// Logical Terminal address (12 characters). BIC + terminal letter + branch.
    /// Example: BANKBEBBAXXX or BFOOARBSAXXX.
    /// </summary>
    public string LogicalTerminal { get; set; } = string.Empty;

    /// <summary>
    /// Session Number (4 digits, padded with zeros).
    /// </summary>
    public string SessionNumber { get; set; } = "0000";

    /// <summary>
    /// Sequence Number (6 digits, padded with zeros).
    /// </summary>
    public string SequenceNumber { get; set; } = "000000";

    /// <summary>
    /// Initializes an empty Block 1 with standard FIN defaults.
    /// </summary>
    public SwiftBlock1() { }

    /// <summary>
    /// Initializes Block 1 with specified components.
    /// </summary>
    public SwiftBlock1(string applicationId, string serviceId, string logicalTerminal, string sessionNumber, string sequenceNumber)
    {
        ApplicationId = applicationId ?? ApplicationIdFin;
        ServiceId = serviceId ?? ServiceIdFin;
        LogicalTerminal = logicalTerminal ?? string.Empty;
        SessionNumber = sessionNumber ?? "0000";
        SequenceNumber = sequenceNumber ?? "000000";
    }

    /// <summary>
    /// Parses a Block 1 string value.
    /// Example: "F01BANKBEBBAXXX2222123456" or "1:F01BANKBEBBAXXX2222123456" or "{1:F01...}".
    /// </summary>
    public SwiftBlock1(string value, bool lenient = false)
    {
        SetValue(value, lenient);
    }

    /// <inheritdoc />
    public override string Value
    {
        get
        {
            var sb = new StringBuilder();
            sb.Append(string.IsNullOrEmpty(ApplicationId) ? ApplicationIdFin : ApplicationId);
            sb.Append(string.IsNullOrEmpty(ServiceId) ? ServiceIdFin : ServiceId);

            string lt = LogicalTerminal ?? string.Empty;
            if (lt.Length < 12)
            {
                lt = lt.PadRight(12, 'X');
            }
            sb.Append(lt.Substring(0, Math.Min(12, lt.Length)));

            string ses = SessionNumber ?? "0000";
            if (ses.Length < 4) ses = ses.PadLeft(4, '0');
            sb.Append(ses.Substring(0, Math.Min(4, ses.Length)));

            string seq = SequenceNumber ?? "000000";
            if (seq.Length < 6) seq = seq.PadLeft(6, '0');
            sb.Append(seq.Substring(0, Math.Min(6, seq.Length)));

            return sb.ToString();
        }
        set => SetValue(value, true);
    }

    /// <summary>
    /// Sets values from a raw string.
    /// </summary>
    public void SetValue(string value, bool lenient)
    {
        if (string.IsNullOrEmpty(value))
        {
            Clear();
            return;
        }

        string val = value.Trim();
        if (val.StartsWith("{1:"))
        {
            val = val.Substring(3);
            if (val.EndsWith("}")) val = val.Substring(0, val.Length - 1);
        }
        else if (val.StartsWith("1:"))
        {
            val = val.Substring(2);
        }

        int offset = 0;
        int len = val.Length;

        if (!lenient && len < 25)
        {
            throw new ArgumentException($"Block 1 value '{value}' has invalid length {len}. Expected at least 25 characters.", nameof(value));
        }

        if (offset < len)
        {
            ApplicationId = GetValuePart(val, offset, 1);
            offset += 1;
        }
        if (offset < len)
        {
            ServiceId = GetValuePart(val, offset, 2);
            offset += 2;
        }
        if (offset < len)
        {
            LogicalTerminal = GetValuePart(val, offset, 12);
            offset += 12;
        }
        if (offset < len)
        {
            SessionNumber = GetValuePart(val, offset, 4);
            offset += 4;
        }
        if (offset < len)
        {
            SequenceNumber = lenient ? GetValuePart(val, offset) : GetValuePart(val, offset, 6);
        }
    }

    /// <inheritdoc />
    public override void Clear()
    {
        ApplicationId = ApplicationIdFin;
        ServiceId = ServiceIdFin;
        LogicalTerminal = string.Empty;
        SessionNumber = "0000";
        SequenceNumber = "000000";
    }

    /// <inheritdoc />
    public bool Equals(SwiftBlock1? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return string.Equals(ApplicationId, other.ApplicationId, StringComparison.Ordinal)
            && string.Equals(ServiceId, other.ServiceId, StringComparison.Ordinal)
            && string.Equals(LogicalTerminal, other.LogicalTerminal, StringComparison.Ordinal)
            && string.Equals(SessionNumber, other.SessionNumber, StringComparison.Ordinal)
            && string.Equals(SequenceNumber, other.SequenceNumber, StringComparison.Ordinal);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as SwiftBlock1);

    /// <inheritdoc />
    public override int GetHashCode()
    {
#if NETSTANDARD2_0
        unchecked
        {
            int hash = 17;
            hash = hash * 31 + (ApplicationId?.GetHashCode() ?? 0);
            hash = hash * 31 + (ServiceId?.GetHashCode() ?? 0);
            hash = hash * 31 + (LogicalTerminal?.GetHashCode() ?? 0);
            hash = hash * 31 + (SessionNumber?.GetHashCode() ?? 0);
            hash = hash * 31 + (SequenceNumber?.GetHashCode() ?? 0);
            return hash;
        }
#else
        return HashCode.Combine(ApplicationId, ServiceId, LogicalTerminal, SessionNumber, SequenceNumber);
#endif
    }
}
