using System;
using System.IO;
using System.Text;
using ProwideCore.Model;

namespace ProwideCore.IO;

/// <summary>
/// Writes SwiftMessage objects into standard SWIFT FIN message text.
/// Adheres strictly to SWIFT EOL conventions (CRLF) and block envelope formatting.
/// </summary>
public class SwiftWriter
{
    public const string SwiftEol = "\r\n";

    /// <summary>
    /// Writes the message into a FIN string.
    /// </summary>
    public static string WriteMessage(SwiftMessage message, bool ignoreEmptyBlocks = false)
    {
        if (message == null) throw new ArgumentNullException(nameof(message));
        var sb = new StringBuilder();
        using var writer = new StringWriter(sb);
        WriteMessage(message, writer, ignoreEmptyBlocks);
        return sb.ToString();
    }

    /// <summary>
    /// Writes the message to a TextWriter.
    /// </summary>
    public static void WriteMessage(SwiftMessage message, TextWriter writer, bool ignoreEmptyBlocks = false)
    {
        if (message == null) throw new ArgumentNullException(nameof(message));
        if (writer == null) throw new ArgumentNullException(nameof(writer));

        // Block 1
        if (message.Block1 != null && (!ignoreEmptyBlocks || !message.Block1.IsEmpty))
        {
            writer.Write("{1:");
            writer.Write(message.Block1.Value);
            writer.Write("}");
        }

        // Block 2
        if (message.Block2 != null && (!ignoreEmptyBlocks || !message.Block2.IsEmpty))
        {
            writer.Write("{2:");
            writer.Write(message.Block2.Value);
            writer.Write("}");
        }

        // Block 3
        if (message.Block3 != null && (!ignoreEmptyBlocks || !message.Block3.IsEmpty))
        {
            writer.Write("{3:");
            WriteTagListBlock(message.Block3, writer);
            writer.Write("}");
        }

        // Block 4
        if (message.Block4 != null && (!ignoreEmptyBlocks || !message.Block4.IsEmpty))
        {
            writer.Write("{4:");
            // Determine if Block 4 should be formatted as text block or tag block
            bool isTextBlock = IsTextBlock4(message);
            if (isTextBlock)
            {
                writer.Write(SwiftEol);
                foreach (var tag in message.Block4)
                {
                    writer.Write(":");
                    writer.Write(tag.Name);
                    writer.Write(":");
                    // Normalize line breaks in value to CRLF
                    string normVal = NormalizeEols(tag.Value);
                    writer.Write(normVal);
                    writer.Write(SwiftEol);
                }
                writer.Write("-}");
            }
            else
            {
                WriteTagListBlock(message.Block4, writer);
                writer.Write("}");
            }
        }

        // Block 5
        if (message.Block5 != null && (!ignoreEmptyBlocks || !message.Block5.IsEmpty))
        {
            writer.Write("{5:");
            WriteTagListBlock(message.Block5, writer);
            writer.Write("}");
        }

        // User blocks
        if (message.UserBlocks != null)
        {
            foreach (var ub in message.UserBlocks)
            {
                if (!ignoreEmptyBlocks || !ub.IsEmpty)
                {
                    writer.Write("{");
                    writer.Write(string.IsNullOrEmpty(ub.BlockName) ? "S" : ub.BlockName);
                    writer.Write(":");
                    WriteTagListBlock(ub, writer);
                    writer.Write("}");
                }
            }
        }
    }

    private static bool IsTextBlock4(SwiftMessage m)
    {
        // Service messages (appId != 'F' or serviceId != '01' or category 0) use tag-block format
        if (m.Block1 != null && !string.IsNullOrEmpty(m.Block1.Value))
        {
            if (m.Block1.ApplicationId != "F" || m.Block1.ServiceId != "01")
            {
                return false;
            }
        }
        if (m.Block2 != null && !string.IsNullOrEmpty(m.Block2.MessageType))
        {
            if (m.Block2.MessageType.StartsWith("0"))
            {
                return false;
            }
        }
        return true;
    }

    private static void WriteTagListBlock(SwiftTagListBlock block, TextWriter writer)
    {
        foreach (var tag in block)
        {
            writer.Write("{");
            writer.Write(tag.Name);
            if (!string.IsNullOrEmpty(tag.Value))
            {
                writer.Write(":");
                writer.Write(tag.Value);
            }
            writer.Write("}");
        }
    }

    private static string NormalizeEols(string s)
    {
        if (string.IsNullOrEmpty(s)) return string.Empty;
        return s.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", SwiftEol);
    }
}
