using CryptoExchange.Net.Converters;
using Newtonsoft.Json;
using System;

namespace Binance.Net.Objects
{
    public class BinanceDeliveryLeverage
    {
        [JsonProperty("symbol")]
        public string Symbol { get; set; }

        [JsonProperty("maxQty")]
        public decimal MaxQty { get; set; }

        [JsonProperty("leverage")]
        public int Leverage { get; set; }
    }
}
