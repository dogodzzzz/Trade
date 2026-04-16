using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using CryptoExchange.Net.Converters;

namespace Binance.Net.Objects
{
    /// <summary>
    /// Information about an account
    /// </summary>
    public class BinanceDeliveryAccountInfo
    {
        [JsonProperty("feeTier")]
        public decimal FeeTier { get; set; }

        [JsonProperty("canTrade")]
        public bool CanTrade { get; set; }

        [JsonProperty("canDeposit")]
        public bool CanDeposit { get; set; }

        [JsonProperty("canWithdraw")]
        public bool CanWithdraw { get; set; }

        [JsonProperty("updateTime"), JsonConverter(typeof(TimestampConverter))]
        public DateTime UpdateTime { get; set; }

        [JsonProperty("assets")]
        public List<BinanceContractRestBalance> Balances { get; set; }

        [JsonProperty("positions")]
        public List<BinanceRestPosition> Positions { get; set; }
    }
}
