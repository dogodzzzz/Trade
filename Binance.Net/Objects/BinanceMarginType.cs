using Newtonsoft.Json;
using System;
using CryptoExchange.Net.Converters;

namespace Binance.Net.Objects
{
    public class BinanceMarginType
    {
        [JsonProperty("code")]
        public decimal Code { get; set; }

        [JsonProperty("msg")]
        public string Msg { get; set; }
    }
}
