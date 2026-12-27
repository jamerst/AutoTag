using System.Text.Json;
using System.Text.Json.Serialization;
using AutoTag.Core.Files;

namespace AutoTag.Core.Config;

public class IgnoredFileJsonConverter : JsonConverter<IgnoredFile>
{
    public override IgnoredFile Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        IgnoredFile.Parse(reader.GetString()!);

    public override void Write(Utf8JsonWriter writer, IgnoredFile value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString());
}