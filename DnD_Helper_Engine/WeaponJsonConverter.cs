using DnD_Helper_Engine;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class WeaponJsonConverter : JsonConverter<Weapon>
{
    public override Weapon Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var jsonDoc = JsonDocument.ParseValue(ref reader);
        var root = jsonDoc.RootElement;

        // Decide type based on JSON content
        if (root.TryGetProperty("Bullets", out _))
        {
            return JsonSerializer.Deserialize<Ranged_Weapon>(root.GetRawText(), options);
        }
        else
        {
            return JsonSerializer.Deserialize<Melee_Weapon>(root.GetRawText(), options);
        }
    }

    public override void Write(Utf8JsonWriter writer, Weapon value, JsonSerializerOptions options)
    {
        if (value is Ranged_Weapon ranged)
            JsonSerializer.Serialize(writer, ranged, options);
        else
            JsonSerializer.Serialize(writer, (Melee_Weapon)value, options);
    }

  
}
