using System.Collections.Generic;
using Newtonsoft.Json;
using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Attributes;
using System;

namespace Binance.Net.Objects
{
    /// <summary>
    /// The order book for a asset
    /// </summary>
    public class BinanceDeliveryOrderBook : BinanceOrderBook
    {
        [JsonProperty("symbol")]
        public string Symbol { get; set; }

        [JsonProperty("pair")]
        public string Pair { get; set; }
    }
}
