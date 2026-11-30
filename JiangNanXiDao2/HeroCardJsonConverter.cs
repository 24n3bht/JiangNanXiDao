using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace JiangNanXiDao2
{
    internal class HeroCardJsonConverter:JsonConverter
    {
        public override bool CanConvert(Type objectType) => typeof(HeroCard).IsAssignableFrom(objectType);
        public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
        {
            JObject jo = JObject.Load(reader);
            string type = (string)jo["cardType"];

            HeroCard card;
            switch (type)
            {
                case "EffectHero":
                    card = new EffectHero();
                    break;
                default:
                    card = new HeroCard();
                    break;
            }
            serializer.Populate(jo.CreateReader(), card);
            return card;
        }

        public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}
