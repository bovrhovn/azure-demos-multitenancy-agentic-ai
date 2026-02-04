using System.Text.Json;
using System.Text.Json.Serialization;
using System.Globalization;
using MTOA.Entities;

namespace MTOA.Data.AI;


public class LinkGenerationModelConverter : JsonConverter<LinkGenerationModel>
{
    public override LinkGenerationModel? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        var title = root.TryGetProperty("title", out var titleEl) ? titleEl.GetString() : string.Empty;
        var description = root.TryGetProperty("description", out var descEl) ? descEl.GetString() : string.Empty;
        var link = root.TryGetProperty("link", out var linkEl) ? linkEl.GetString() : string.Empty;
        var published = root.TryGetProperty("published", out var pubEl) ? pubEl.GetString() : null;

        var now = DateTime.UtcNow;

        return new LinkGenerationModel
        {
            Title = title ?? string.Empty,
            Description = description ?? string.Empty,
            Url = link ?? string.Empty,
            LastUpdated = ParseDateOrDefault(published, now)
        };
    }

    public override void Write(Utf8JsonWriter writer, LinkGenerationModel value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("title", value.Title);
        writer.WriteString("description", value.Description);
        writer.WriteString("link", value.Url);
        writer.WriteString("published", value.LastUpdated.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        writer.WriteEndObject();
    }

    private static DateTime ParseDateOrDefault(string? providedDate, DateTime defaultValue)
    {
        if (string.IsNullOrWhiteSpace(providedDate)) return defaultValue;

        // Try common ISO formats first
        if (DateTime.TryParse(providedDate, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var dt))
            return dt;
        
        return DateTime.TryParseExact(providedDate, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out dt) ? dt : defaultValue;
    }
}
