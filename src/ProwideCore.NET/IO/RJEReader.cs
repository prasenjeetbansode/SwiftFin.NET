using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ProwideCore.Model;

namespace ProwideCore.IO;

/// <summary>
/// Reader for batch RJE (Remote Job Entry) files.
/// RJE files contain multiple SWIFT FIN messages separated by the '$' character delimiter.
/// </summary>
public class RJEReader : IEnumerable<SwiftMessage>, IDisposable
{
    public const char DefaultSplitChar = '$';

    private readonly TextReader _reader;
    private readonly bool _ownsReader;
    private readonly char _splitChar;

    public RJEReader(string content, char splitChar = DefaultSplitChar)
    {
        if (content == null) throw new ArgumentNullException(nameof(content));
        _reader = new StringReader(content);
        _ownsReader = true;
        _splitChar = splitChar;
    }

    public RJEReader(TextReader reader, char splitChar = DefaultSplitChar)
    {
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
        _ownsReader = false;
        _splitChar = splitChar;
    }

    public RJEReader(Stream stream, Encoding? encoding = null, char splitChar = DefaultSplitChar)
    {
        if (stream == null) throw new ArgumentNullException(nameof(stream));
        _reader = new StreamReader(stream, encoding ?? Encoding.UTF8);
        _ownsReader = true;
        _splitChar = splitChar;
    }

    /// <summary>
    /// Reads all messages from the RJE source into a list.
    /// </summary>
    public List<SwiftMessage> ReadAll()
    {
        var list = new List<SwiftMessage>();
        foreach (var msg in this)
        {
            list.Add(msg);
        }
        return list;
    }

    /// <summary>
    /// Reads all raw message strings from the RJE source.
    /// </summary>
    public List<string> ReadAllRaw()
    {
        var list = new List<string>();
        while (TryReadNextRaw(out string? raw))
        {
            if (!string.IsNullOrWhiteSpace(raw))
            {
                list.Add(raw!);
            }
        }
        return list;
    }

    /// <summary>
    /// Reads the next message, or returns null when end is reached.
    /// </summary>
    public SwiftMessage? NextMessage()
    {
        if (TryReadNextRaw(out string? raw) && !string.IsNullOrWhiteSpace(raw))
        {
            return SwiftParser.Parse(raw!);
        }
        return null;
    }

    private bool TryReadNextRaw(out string? rawMessage)
    {
        var sb = new StringBuilder();
        int ch;
        bool foundContent = false;

        while ((ch = _reader.Read()) != -1)
        {
            char c = (char)ch;

            if (c == _splitChar)
            {
                // In some systems, $$ is used as separator; skip duplicate split characters
                while (_reader.Peek() == _splitChar)
                {
                    _reader.Read();
                }

                if (foundContent)
                {
                    rawMessage = sb.ToString().Trim();
                    return true;
                }
                continue;
            }

            // Skip control characters SOH (0x01) and ETX (0x03)
            if (c == 0x01 || c == 0x03)
            {
                continue;
            }

            sb.Append(c);
            if (!char.IsWhiteSpace(c))
            {
                foundContent = true;
            }
        }

        if (foundContent)
        {
            rawMessage = sb.ToString().Trim();
            return true;
        }

        rawMessage = null;
        return false;
    }

    public IEnumerator<SwiftMessage> GetEnumerator()
    {
        while (TryReadNextRaw(out string? raw))
        {
            if (!string.IsNullOrWhiteSpace(raw))
            {
                yield return SwiftParser.Parse(raw!);
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public void Dispose()
    {
        if (_ownsReader)
        {
            _reader.Dispose();
        }
    }
}
