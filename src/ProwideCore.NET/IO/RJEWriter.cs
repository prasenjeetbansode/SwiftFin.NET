using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ProwideCore.Model;

namespace ProwideCore.IO;

/// <summary>
/// Writer for batch RJE (Remote Job Entry) files.
/// Writes multiple SWIFT FIN messages separated by the '$' character delimiter.
/// </summary>
public class RJEWriter : IDisposable
{
    public const char DefaultSplitChar = '$';

    private readonly TextWriter _writer;
    private readonly bool _ownsWriter;
    private readonly char _splitChar;
    private bool _firstMessage = true;

    public RJEWriter(TextWriter writer, char splitChar = DefaultSplitChar)
    {
        _writer = writer ?? throw new ArgumentNullException(nameof(writer));
        _ownsWriter = false;
        _splitChar = splitChar;
    }

    public RJEWriter(Stream stream, Encoding? encoding = null, char splitChar = DefaultSplitChar)
    {
        if (stream == null) throw new ArgumentNullException(nameof(stream));
        _writer = new StreamWriter(stream, encoding ?? Encoding.UTF8);
        _ownsWriter = true;
        _splitChar = splitChar;
    }

    /// <summary>
    /// Writes a single SwiftMessage to the RJE stream.
    /// </summary>
    public void Write(SwiftMessage message)
    {
        if (message == null) throw new ArgumentNullException(nameof(message));
        Write(message.ToFin());
    }

    /// <summary>
    /// Writes raw SWIFT FIN string to the RJE stream.
    /// </summary>
    public void Write(string fin)
    {
        if (string.IsNullOrWhiteSpace(fin)) return;

        if (!_firstMessage)
        {
            _writer.Write(SwiftWriter.SwiftEol);
            _writer.Write(_splitChar);
            _writer.Write(SwiftWriter.SwiftEol);
        }
        else
        {
            _firstMessage = false;
        }

        _writer.Write(fin.Trim());
    }

    /// <summary>
    /// Writes an entire collection of messages to an RJE string.
    /// </summary>
    public static string WriteAll(IEnumerable<SwiftMessage> messages, char splitChar = DefaultSplitChar)
    {
        if (messages == null) throw new ArgumentNullException(nameof(messages));
        var sb = new StringBuilder();
        using (var writer = new StringWriter(sb))
        using (var rjeWriter = new RJEWriter(writer, splitChar))
        {
            foreach (var msg in messages)
            {
                rjeWriter.Write(msg);
            }
        }
        return sb.ToString();
    }

    public void Flush() => _writer.Flush();

    public void Dispose()
    {
        if (_ownsWriter)
        {
            _writer.Dispose();
        }
    }
}
