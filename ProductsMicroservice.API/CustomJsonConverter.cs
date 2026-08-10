using System.Text.Json;
using System.Text.Json.Serialization;
using BusinessLogicLayer.DTOs;

namespace ProductsMicroservice.API;

public class CustomJsonConverter : JsonConverter<CategoryOptions>
{
    public override CategoryOptions Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        string? value = reader.GetString()?.Trim().ToLowerInvariant();

        return value switch
        {
            "accessories" => CategoryOptions.Accessories,
            "electronics" => CategoryOptions.Electronics,
            "furniture" => CategoryOptions.Furniture,
            "homeappliances" => CategoryOptions.HomeAppliances,
            _ => throw new JsonException("Invalid Category.")
        };
    }

    public override void Write(Utf8JsonWriter writer, CategoryOptions value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}