using System;
using ProwideCore.IO;

namespace ProwideCore.Model.MT;

/// <summary>
/// Factory for creating typed MT instances (<see cref="MT103"/>, <see cref="MT202"/>, <see cref="MT940"/>, etc.)
/// based on the message type in Block 2.
/// </summary>
public static class MTFactory
{
    /// <summary>
    /// Parses a raw FIN string and returns the corresponding typed AbstractMT instance.
    /// </summary>
    public static AbstractMT Create(string fin)
    {
        var msg = SwiftParser.Parse(fin);
        return Create(msg);
    }

    /// <summary>
    /// Wraps a SwiftMessage instance into the appropriate typed AbstractMT class.
    /// </summary>
    public static AbstractMT Create(SwiftMessage msg)
    {
        if (msg == null) throw new ArgumentNullException(nameof(msg));

        string mt = msg.MessageType ?? string.Empty;
        return mt switch
        {
            MT103.MtType => new MT103(msg),
            MT202.MtType => new MT202(msg),
            MT940.MtType => new MT940(msg),
            MT950.MtType => new MT950(msg),
            _ => new GenericMT(msg)
        };
    }
}
