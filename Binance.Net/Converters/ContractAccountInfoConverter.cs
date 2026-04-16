using System;
using System.Collections.Generic;
using Binance.Net.Objects;
using CryptoExchange.Net.Converters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Binance.Net.Converters
{
    public class ContractAccountInfoConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return true;
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            BinanceContractAccountData data = new BinanceContractAccountData();
            var tokens = JArray.ReadFrom(reader);
            if (tokens.HasValues)
            {
                JToken jBalance = tokens.SelectToken("B");
                foreach (var t in jBalance)
                {
                    BinanceContractBalance balance = new BinanceContractBalance()
                    {
                        Asset = t.SelectToken("a").ToObject<string>(),
                        Balance = t.SelectToken("wb").ToObject<decimal>()
                    };
                    data.Balances.Add(balance);
                }
                JToken jp = tokens.SelectToken("P");
                foreach (var t in jp)
                {
                    BinancePosition position = new BinancePosition();
                    position.Symbol = t.SelectToken("s").ToObject<string>();
                    position.PositionAmount = t.SelectToken("pa").ToObject<decimal>();
                    position.EntryPrice = t.SelectToken("ep").ToObject<decimal>();
                    position.PositionSide = t.SelectToken("ps").ToObject<string>();
                    data.Positions.Add(position);
                }
            }
            return data;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}
