using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProwideCore.Model;

/// <summary>
/// JSON converter for polymorphic SwiftBlock2 (SwiftBlock2Input / SwiftBlock2Output).
/// </summary>
public class SwiftBlock2Converter : JsonConverter<SwiftBlock2>
{
    public override SwiftBlock2? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null) return null;

        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        // Check if serialized as a raw value or object with Value property
        if (root.ValueKind == JsonValueKind.String)
        {
            return SwiftBlock2.Parse(root.GetString() ?? string.Empty);
        }

        if (root.TryGetProperty("Value", out var valProp) && valProp.ValueKind == JsonValueKind.String)
        {
            return SwiftBlock2.Parse(valProp.GetString() ?? string.Empty);
        }

        // Check for ReceiverAddress (Input) or MIR / InputTime (Output)
        if (root.TryGetProperty("ReceiverAddress", out _))
        {
            return JsonSerializer.Deserialize<SwiftBlock2Input>(root.GetRawText(), options);
        }

        if (root.TryGetProperty("MIR", out _) || root.TryGetProperty("InputTime", out _))
        {
            return JsonSerializer.Deserialize<SwiftBlock2Output>(root.GetRawText(), options);
        }

        return JsonSerializer.Deserialize<SwiftBlock2Input>(root.GetRawText(), options);
    }

    public override void Write(Utf8JsonWriter writer, SwiftBlock2 value, JsonSerializerOptions options)
    {
        if (value is SwiftBlock2Input input)
        {
            JsonSerializer.Serialize(writer, input, options);
        }
        else if (value is SwiftBlock2Output output)
        {
            JsonSerializer.Serialize(writer, output, options);
        }
        else
        {
            writer.WriteStringValue(value.Value);
        }
    }
}
