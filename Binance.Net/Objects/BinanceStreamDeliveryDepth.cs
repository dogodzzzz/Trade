using CryptoExchange.Net.Converters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Binance.Net.Objects
{
    /// <summary>
    /// Update data about an order book for a symbol
    /// </summary>
    public class BinanceStreamDeliveryDepth : BinanceStreamContractDepth
    {
        [JsonProperty("ps")]
        public string Pair { get; set; }
    }
}
