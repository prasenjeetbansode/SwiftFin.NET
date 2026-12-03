using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ProwideCore.Model;

namespace ProwideCore.IO;

/// <summary>
/// Writer for legacy DOS-PCC files.
/// In PPC files, messages are framed between SOH (0x01) and ETX (0x03) control bytes.
/// </summary>
public class PPCWriter : IDisposable
{
    private const char SOH = (char)0x01;
    private const char ETX = (char)0x03;

    private readonly TextWriter _writer;
    private readonly bool _ownsWriter;

    public PPCWriter(TextWriter writer)
    {
        _writer = writer ?? throw new ArgumentNullException(nameof(writer));
        _ownsWriter = false;
    }

    public PPCWriter(Stream stream, Encoding? encoding = null)
    {
        if (stream == null) throw new ArgumentNullException(nameof(stream));
        _writer = new StreamWriter(stream, encoding ?? Encoding.UTF8);
        _ownsWriter = true;
    }

    public void Write(SwiftMessage message)
    {
        if (message == null) throw new ArgumentNullException(nameof(message));
        Write(message.ToFin());
    }

    public void Write(string fin)
    {
        if (string.IsNullOrWhiteSpace(fin)) return;
        _writer.Write(SOH);
        _writer.Write(fin.Trim());
        _writer.Write(ETX);
    }

    public static string WriteAll(IEnumerable<SwiftMessage> messages)
    {
        if (messages == null) throw new ArgumentNullException(nameof(messages));
        var sb = new StringBuilder();
        using (var writer = new StringWriter(sb))
        using (var ppcWriter = new PPCWriter(writer))
        {
            foreach (var msg in messages)
            {
                ppcWriter.Write(msg);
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
