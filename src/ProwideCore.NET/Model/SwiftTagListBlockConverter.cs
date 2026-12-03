using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProwideCore.Model;

/// <summary>
/// JSON converter for SwiftTagListBlock subclasses (Block 3, Block 4, Block 5, UserBlocks).
/// Serializes the block as an array of Tag objects.
/// </summary>
public class SwiftTagListBlockConverter<T> : JsonConverter<T> where T : SwiftTagListBlock, new()
{
    public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null) return null;

        var block = new T();

        if (reader.TokenType == JsonTokenType.StartArray)
        {
            var tags = JsonSerializer.Deserialize<List<Tag>>(ref reader, options);
            if (tags != null)
            {
                block.AddRange(tags);
            }
            return block;
        }

        if (reader.TokenType == JsonTokenType.StartObject)
        {
            using var doc = JsonDocument.ParseValue(ref reader);
            if (doc.RootElement.TryGetProperty("Tags", out var tagsElem) && tagsElem.ValueKind == JsonValueKind.Array)
            {
                var tags = JsonSerializer.Deserialize<List<Tag>>(tagsElem.GetRawText(), options);
                if (tags != null)
                {
                    block.AddRange(tags);
                }
            }
            return block;
        }

        return block;
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        foreach (var tag in value.Tags)
        {
            JsonSerializer.Serialize(writer, tag, options);
        }
        writer.WriteEndArray();
    }
}
