using System;
using Newtonsoft.Json;
using CryptoExchange.Net.Converters;

namespace Binance.Net.Objects
{
    public class BinanceDeliveryStreamBookTicker : BinanceContractStreamBookTicker
    {
        [JsonProperty("ps")]
        public string Pair { get; set; }

    }
}
