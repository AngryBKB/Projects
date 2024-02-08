using System;
using Newtonsoft.Json;

namespace Examples
{
    [JsonObject(MemberSerialization.Fields)]
    [JsonConverter(typeof(LFloatConverter))]
    public partial struct LFloat
    {
        
    }

    public class LFloatConverter : JsonConverter<LFloat>
    {
        public override void WriteJson(JsonWriter writer, LFloat value, JsonSerializer serializer)
        {
            writer.WriteValue(value.GetRaw());
        }

        public override LFloat ReadJson(JsonReader reader, Type objectType, LFloat existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Integer && reader.Value != null)
            {
                var value = (long)reader.Value;
                return new LFloat((int)value);
            }
            
            return LFloat.zero;
        }
    }
}