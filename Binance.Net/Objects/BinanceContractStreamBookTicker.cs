using System;
using Newtonsoft.Json;
using CryptoExchange.Net.Converters;

namespace Binance.Net.Objects
{
    public class BinanceContractStreamBookTicker
    {
        [JsonProperty("u")]
        public long u { get; set; }

        [JsonProperty("s")]
        public string Symbol { get; set; }

        [JsonProperty("b")]
        public decimal Bid { get; set; }

        [JsonProperty("B")]
        public decimal BidVolume { get; set; }

        [JsonProperty("a")]
        public decimal Ask { get; set; }

        [JsonProperty("A")]
        public decimal AskVolume { get; set; }
    }
}
