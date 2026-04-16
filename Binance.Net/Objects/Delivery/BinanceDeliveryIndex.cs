using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters;
using Newtonsoft.Json;
using System;

namespace Binance.Net.Objects
{
    public class BinanceDeliveryIndex
    {
        [JsonProperty("symbol")]
        public string Symbol { get; set; }

        [JsonProperty("pair"), JsonOptionalProperty]
        public string Pair { get; set; }

        /// <summary>
        /// 标记价格
        /// </summary>
        [JsonProperty("markPrice")]
        public decimal MarkPrice { get; set; }

        /// <summary>
        /// 指数价格
        /// </summary>
        [JsonProperty("indexPrice")]
        public decimal IndexPrice { get; set; }

        /// <summary>
        /// 预估结算价,仅在交割开始前最后一小时有意义
        /// </summary>
        [JsonProperty("estimatedSettlePrice")]
        public decimal EstimatedSettlePrice { get; set; }

        /// <summary>
        /// 最近更新的资金费率, 只对永续合约有效，其他合约返回""
        /// </summary>
        [JsonProperty("lastFundingRate")]
        public decimal? LastFundingRate { get; set; }

        [JsonProperty("interestRate")]
        public decimal? InterestRate { get; set; }

        /// <summary>
        /// 下次资金费时间，只对永续合约有效，其他合约返回0
        /// </summary>
        [JsonProperty("nextFundingTime")]
        public long NextFundingTime { get; set; }

        /// <summary>
        /// 杠杆倍数
        /// </summary>
        [JsonProperty("time"),JsonConverter(typeof(TimestampConverter))]
        public DateTime Time { get; set; }
    }
}
