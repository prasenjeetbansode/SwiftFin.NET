using System;
using ProwideCore.IO;

namespace ProwideCore.Model.MT;

/// <summary>
/// Generic MT message wrapper for message types that do not have a specialized class.
/// </summary>
public class GenericMT : AbstractMT
{
    private readonly string _messageType;

    public override string MessageType => _messageType;

    public GenericMT(SwiftMessage message) : base(message)
    {
        _messageType = message.MessageType ?? "Unknown";
    }

    public GenericMT(string messageType) : base()
    {
        _messageType = messageType ?? "Unknown";
        if (SwiftMessage.Block2 is SwiftBlock2Input b2)
        {
            b2.MessageType = _messageType;
        }
    }
}
