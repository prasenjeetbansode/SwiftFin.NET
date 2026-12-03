using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ProwideCore.Model;

namespace ProwideCore.IO;

/// <summary>
/// High-speed FIN parser for SWIFT MT messages.
/// Parses raw SWIFT FIN strings, TextReaders, and streams into <see cref="SwiftMessage"/> objects.
/// Supports standard text blocks, tag blocks, nested service blocks, ACK/NAK messages, and user-defined blocks.
/// </summary>
public class SwiftParser
{
    /// <summary>
    /// Parses a raw SWIFT FIN message string.
    /// </summary>
    /// <param name="fin">Raw SWIFT message string.</param>
    /// <returns>Parsed SwiftMessage instance.</returns>
    public static SwiftMessage Parse(string fin)
    {
        if (string.IsNullOrWhiteSpace(fin))
        {
            return new SwiftMessage();
        }

        var parser = new SwiftParser();
        return parser.ParseInternal(fin);
    }

    /// <summary>
    /// Parses a SWIFT FIN message from a TextReader.
    /// </summary>
    public static SwiftMessage Parse(TextReader reader)
    {
        if (reader == null) throw new ArgumentNullException(nameof(reader));
        return Parse(reader.ReadToEnd());
    }

    /// <summary>
    /// Parses a SWIFT FIN message from a Stream.
    /// </summary>
    public static SwiftMessage Parse(Stream stream, Encoding? encoding = null)
    {
        if (stream == null) throw new ArgumentNullException(nameof(stream));
        using var reader = new StreamReader(stream, encoding ?? Encoding.UTF8, true, 4096, true);
        return Parse(reader.ReadToEnd());
    }

    private SwiftMessage ParseInternal(string content)
    {
        var msg = new SwiftMessage();
        int index = 0;
        int len = content.Length;

        // Skip leading whitespace / control chars (SOH, STX, etc.)
        while (index < len && (char.IsWhiteSpace(content[index]) || content[index] < 0x20))
        {
            index++;
        }

        while (index < len)
        {
            // Find next block start '{'
            int openBrace = content.IndexOf('{', index);
            if (openBrace == -1)
            {
                string leftover = content.Substring(index).Trim();
                if (!string.IsNullOrEmpty(leftover))
                {
                    msg.UnparsedTexts.Add(leftover);
                }
                break;
            }

            // Record any text between previous index and '{' as unparsed text
            if (openBrace > index)
            {
                string unparsed = content.Substring(index, openBrace - index).Trim();
                if (!string.IsNullOrEmpty(unparsed) && unparsed != "\u0001" && unparsed != "\u0003")
                {
                    msg.UnparsedTexts.Add(unparsed);
                }
            }

            // Identify block identifier
            int colonIndex = content.IndexOf(':', openBrace);
            if (colonIndex == -1 || colonIndex > openBrace + 4)
            {
                // Not a valid block start, skip '{'
                index = openBrace + 1;
                continue;
            }

            string blockId = content.Substring(openBrace + 1, colonIndex - openBrace - 1).Trim();
            int blockContentStart = colonIndex + 1;

            if (blockId == "4")
            {
                // Block 4 can be a text block or a tag block
                // Check if Block 4 is a tag block: "{4:{"
                bool isTagBlock = false;
                int peek = blockContentStart;
                while (peek < len && (content[peek] == '\r' || content[peek] == '\n' || content[peek] == ' '))
                {
                    peek++;
                }
                if (peek < len && content[peek] == '{')
                {
                    // Tag block inside block 4, e.g. {4:{177:...}{451:...}}
                    isTagBlock = true;
                }

                if (isTagBlock)
                {
                    int blockEnd = FindClosingBrace(content, openBrace);
                    if (blockEnd == -1) blockEnd = len;
                    string blockVal = content.Substring(blockContentStart, blockEnd - blockContentStart);
                    msg.Block4 = ParseTagListBlock<SwiftBlock4>(blockVal);
                    index = blockEnd + 1;
                }
                else
                {
                    // Text block: ends with "\r\n-}" or "-}" or "\n-}"
                    int blockEnd = FindBlock4TextEnd(content, blockContentStart);
                    if (blockEnd == -1)
                    {
                        // Fallback to simple closing brace
                        blockEnd = content.IndexOf('}', blockContentStart);
                        if (blockEnd == -1) blockEnd = len;
                    }

                    string textContent = content.Substring(blockContentStart, blockEnd - blockContentStart);
                    // Remove trailing '-' if present
                    if (textContent.EndsWith("-"))
                    {
                        textContent = textContent.Substring(0, textContent.Length - 1);
                    }
                    if (textContent.EndsWith("\r\n")) textContent = textContent.Substring(0, textContent.Length - 2);
                    else if (textContent.EndsWith("\n")) textContent = textContent.Substring(0, textContent.Length - 1);

                    msg.Block4 = ParseBlock4Text(textContent);
                    index = blockEnd + (content[blockEnd] == '}' ? 1 : 0);
                }
            }
            else if (blockId == "1")
            {
                int blockEnd = FindClosingBrace(content, openBrace);
                if (blockEnd == -1) blockEnd = len;
                string blockVal = content.Substring(blockContentStart, blockEnd - blockContentStart);
                msg.Block1 = new SwiftBlock1(blockVal, true);
                index = blockEnd + 1;
            }
            else if (blockId == "2")
            {
                int blockEnd = FindClosingBrace(content, openBrace);
                if (blockEnd == -1) blockEnd = len;
                string blockVal = content.Substring(blockContentStart, blockEnd - blockContentStart);
                msg.Block2 = SwiftBlock2.Parse(blockVal, true);
                index = blockEnd + 1;
            }
            else if (blockId == "3")
            {
                int blockEnd = FindClosingBrace(content, openBrace);
                if (blockEnd == -1) blockEnd = len;
                string blockVal = content.Substring(blockContentStart, blockEnd - blockContentStart);
                msg.Block3 = ParseTagListBlock<SwiftBlock3>(blockVal);
                index = blockEnd + 1;
            }
            else if (blockId == "5")
            {
                int blockEnd = FindClosingBrace(content, openBrace);
                if (blockEnd == -1) blockEnd = len;
                string blockVal = content.Substring(blockContentStart, blockEnd - blockContentStart);
                msg.Block5 = ParseTagListBlock<SwiftBlock5>(blockVal);
                index = blockEnd + 1;
            }
            else
            {
                // User block or unknown block
                int blockEnd = FindClosingBrace(content, openBrace);
                if (blockEnd == -1) blockEnd = len;
                string blockVal = content.Substring(blockContentStart, blockEnd - blockContentStart);
                var userBlock = ParseTagListBlock<SwiftBlockUser>(blockVal);
                msg.UserBlocks.Add(userBlock);
                index = blockEnd + 1;
            }
        }

        return msg;
    }

    /// <summary>
    /// Parses a standard Block 4 text body where fields start with :tag: at the beginning of a line.
    /// </summary>
    public static SwiftBlock4 ParseBlock4Text(string text)
    {
        var b4 = new SwiftBlock4();
        if (string.IsNullOrEmpty(text)) return b4;

        using var reader = new StringReader(text);
        string? line;
        Tag? currentTag = null;
        var valueBuilder = new StringBuilder();

        while ((line = reader.ReadLine()) != null)
        {
            if (line.TrimEnd() == "-")
            {
                // End of Block 4 marker reached
                break;
            }

            // Check if this line starts a new tag: ":<name>:"
            if (line.StartsWith(":") && line.IndexOf(':', 1) > 1)
            {
                // Flush previous tag if any
                if (currentTag != null)
                {
                    currentTag.Value = valueBuilder.ToString();
                    b4.Add(currentTag);
                    valueBuilder.Clear();
                }

                int secondColon = line.IndexOf(':', 1);
                string tagName = line.Substring(1, secondColon - 1);
                string firstLineValue = line.Substring(secondColon + 1);

                currentTag = new Tag { Name = tagName };
                valueBuilder.Append(firstLineValue);
            }
            else
            {
                // Continuation line of the current tag
                if (currentTag != null)
                {
                    valueBuilder.Append("\r\n");
                    valueBuilder.Append(line);
                }
            }
        }

        // Flush last tag
        if (currentTag != null)
        {
            currentTag.Value = valueBuilder.ToString();
            b4.Add(currentTag);
        }

        return b4;
    }

    /// <summary>
    /// Parses tag-list blocks with syntax like {tag:val}{tag:val}.
    /// </summary>
    public static T ParseTagListBlock<T>(string content) where T : SwiftTagListBlock, new()
    {
        var block = new T();
        if (string.IsNullOrEmpty(content)) return block;

        int i = 0;
        int len = content.Length;
        while (i < len)
        {
            int tagOpen = content.IndexOf('{', i);
            if (tagOpen == -1) break;

            int tagEnd = FindClosingBrace(content, tagOpen);
            if (tagEnd == -1) break;

            string inner = content.Substring(tagOpen + 1, tagEnd - tagOpen - 1);
            int colon = inner.IndexOf(':');
            if (colon > 0)
            {
                string name = inner.Substring(0, colon).Trim();
                string val = inner.Substring(colon + 1);
                block.Add(name, val);
            }
            else if (!string.IsNullOrWhiteSpace(inner))
            {
                block.Add(inner.Trim(), string.Empty);
            }

            i = tagEnd + 1;
        }

        return block;
    }

    private static int FindClosingBrace(string s, int openIndex)
    {
        int depth = 0;
        for (int i = openIndex; i < s.Length; i++)
        {
            if (s[i] == '{') depth++;
            else if (s[i] == '}')
            {
                depth--;
                if (depth == 0) return i;
            }
        }
        return -1;
    }

    private static int FindBlock4TextEnd(string s, int startIndex)
    {
        // Block 4 text typically ends with "\r\n-}" or "\n-}" or "-}"
        int idx = s.IndexOf("-}", startIndex, StringComparison.Ordinal);
        if (idx != -1)
        {
            return idx + 1; // points to '}'
        }

        // Fallback: look for closing '}' that matches block opening
        return FindClosingBrace(s, startIndex - 3);
    }
}
