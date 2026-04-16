using CryptoExchange.Net.Converters;
using Newtonsoft.Json;
using System;

namespace Binance.Net.Objects
{
    public class BinanceDeliveryFundRate
    {
        [JsonProperty("symbol")]
        public string Symbol { get; set; }

        [JsonProperty("fundingTime")]
        public string FundingTime { get; set; }

        [JsonProperty("fundingRate")]
        public decimal FundingRate { get; set; }
    }
}
