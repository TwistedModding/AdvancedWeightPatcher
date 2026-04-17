using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.WPF.Reflection.Attributes;
using Newtonsoft.Json;

namespace AdvancedWeightPatcher
{
    public class Settings
    {
        public List<Rule> Rules { get; set; } = new();
        
        [SettingName("Blacklisted Plugins")]
        [Tooltip("Select plugins to exclude from patching. These plugins' items will not be modified.")]
        [JsonConverter(typeof(SafeModKeyHashSetConverter))]
        public HashSet<ModKey> BlacklistedPlugins { get; set; } = new();
        
        // Legacy support - will be automatically migrated to BlacklistedPlugins
        [Ignore]
        public List<string> BlacklistedPluginNames { get; set; } = new();
    }

    /// <summary>
    /// Custom JSON converter that safely handles ModKey deserialization, skipping invalid entries
    /// </summary>
    public class SafeModKeyHashSetConverter : JsonConverter<HashSet<ModKey>>
    {
        public override void WriteJson(JsonWriter writer, HashSet<ModKey>? value, JsonSerializer serializer)
        {
            if (value == null)
            {
                writer.WriteNull();
                return;
            }

            writer.WriteStartArray();
            foreach (var modKey in value)
            {
                writer.WriteValue(modKey.ToString());
            }
            writer.WriteEndArray();
        }

        public override HashSet<ModKey> ReadJson(JsonReader reader, Type objectType, HashSet<ModKey>? existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var result = existingValue ?? new HashSet<ModKey>();
            
            if (reader.TokenType == JsonToken.Null)
                return result;

            if (reader.TokenType != JsonToken.StartArray)
                throw new JsonException($"Expected array, got {reader.TokenType}");

            while (reader.Read() && reader.TokenType != JsonToken.EndArray)
            {
                if (reader.TokenType == JsonToken.String)
                {
                    var value = reader.Value?.ToString();
                    if (!string.IsNullOrWhiteSpace(value) && ModKey.TryFromNameAndExtension(value, out var modKey))
                    {
                        result.Add(modKey);
                    }
                    // Silently skip invalid entries instead of throwing an exception
                }
            }

            return result;
        }
    }
}
