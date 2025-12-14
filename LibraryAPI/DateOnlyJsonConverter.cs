using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Globalization;

public class DateOnlyJsonConverter : JsonConverter<DateTime>
{
    private readonly string[] _formats = { "dd.MM.yyyy", "dd-MM-yyyy" };

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var str = reader.GetString();
        if (string.IsNullOrEmpty(str))
            return DateTime.MinValue;

        if (DateTime.TryParseExact(str, _formats, CultureInfo.InvariantCulture,
                                   System.Globalization.DateTimeStyles.None, out var date))
        {
            return date;
        }

        throw new JsonException($"Неправильний формат. Очікується dd.MM.yyyy або dd-MM-yyyy, отримано {str}");
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        if (value == DateTime.MinValue)
        {
            writer.WriteStringValue(string.Empty);
        }
        else
        {
            writer.WriteStringValue(value.ToString("dd.MM.yyyy"));
        }
    }
}
