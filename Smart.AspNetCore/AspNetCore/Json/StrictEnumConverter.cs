namespace Smart.AspNetCore.Json;

using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;

[RequiresDynamicCode("StrictEnumConverter creates a converter for each enum type at runtime. Use JsonStringEnumConverter<TEnum> in Native AOT.")]
public sealed class StrictEnumConverter : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) => typeToConvert.IsEnum;

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        var converterType = typeof(EnumConverter<>).MakeGenericType(typeToConvert);
        return (JsonConverter)Activator.CreateInstance(converterType)!;
    }

#pragma warning disable CA1812
    private sealed class EnumConverter<T> : JsonConverter<T>
        where T : Enum
    {
        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException($"Unexpected token parsing enum. token=[{reader.TokenType}], type=[{typeToConvert}]");
            }

            var value = reader.GetString();
            if ((value is null) || !Enum.IsDefined(typeToConvert, value))
            {
                throw new JsonException($"Invalid enum value. value=[{value}], type=[{typeToConvert}]");
            }

            return (T)Enum.Parse(typeToConvert, value);
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
        {
            var name = value.ToString();
            if (!Char.IsAsciiLetter(name[0]) && !Enum.IsDefined(typeof(T), value) && (name == value.ToString("D")))
            {
                throw new JsonException($"Invalid enum value. value=[{name}], type=[{typeof(T)}]");
            }

            writer.WriteStringValue(name);
        }
    }
#pragma warning restore CA1812
}
