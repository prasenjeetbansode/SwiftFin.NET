using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ProwideCore.Model;

namespace ProwideCore.IO;

/// <summary>
/// Reader for legacy DOS-PCC files.
/// In PPC files, messages are framed between SOH (0x01) and ETX (0x03) control bytes.
/// </summary>
public class PPCReader : IEnumerable<SwiftMessage>, IDisposable
{
    private const int SOH = 0x01;
    private const int ETX = 0x03;

    private readonly TextReader _reader;
    private readonly bool _ownsReader;

    public PPCReader(string content)
    {
        if (content == null) throw new ArgumentNullException(nameof(content));
        _reader = new StringReader(content);
        _ownsReader = true;
    }

    public PPCReader(TextReader reader)
    {
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
        _ownsReader = false;
    }

    public PPCReader(Stream stream, Encoding? encoding = null)
    {
        if (stream == null) throw new ArgumentNullException(nameof(stream));
        _reader = new StreamReader(stream, encoding ?? Encoding.UTF8);
        _ownsReader = true;
    }

    public List<SwiftMessage> ReadAll()
    {
        var list = new List<SwiftMessage>();
        foreach (var msg in this)
        {
            list.Add(msg);
        }
        return list;
    }

    private bool TryReadNextRaw(out string? rawMessage)
    {
        int ch;
        // Search for SOH (0x01) or opening '{'
        while ((ch = _reader.Read()) != -1)
        {
            if (ch == SOH || ch == '{')
            {
                var sb = new StringBuilder();
                if (ch == '{') sb.Append('{');

                while ((ch = _reader.Read()) != -1)
                {
                    if (ch == ETX)
                    {
                        rawMessage = sb.ToString().Trim();
                        return true;
                    }
                    sb.Append((char)ch);
                }

                if (sb.Length > 0)
                {
                    rawMessage = sb.ToString().Trim();
                    return true;
                }
            }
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
