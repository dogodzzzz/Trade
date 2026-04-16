using CryptoExchange.Net.Converters;
using Newtonsoft.Json;
using System;

namespace Binance.Net.Objects
{
    public class BinanceDeliveryPosition
    {
        [JsonProperty("symbol")]
        public string Symbol { get; set; }

        /// <summary>
        /// 仓位数量
        /// </summary>
        [JsonProperty("positionAmt")]
        public decimal PositionAmount { get; set; }

        /// <summary>
        /// 开仓均价
        /// </summary>
        [JsonProperty("entryPrice")]
        public decimal EntryPrice { get; set; }

        /// <summary>
        /// 标记价格
        /// </summary>
        [JsonProperty("markPrice")]
        public decimal MarkPrice { get; set; }

        /// <summary>
        /// 未实现盈亏
        /// </summary>
        [JsonProperty("unRealizedProfit")]
        public decimal UnRealizedProfit { get; set; }

        /// <summary>
        /// 强平价格
        /// </summary>
        [JsonProperty("liquidationPrice")]
        public decimal? LiquidationPrice { get; set; }

        /// <summary>
        /// 杠杆倍数
        /// </summary>
        [JsonProperty("leverage")]
        public int Leverage { get; set; }

        [JsonProperty("MaxQty")]
        public decimal MaxQty { get; set; }

        [JsonProperty("marginType")]
        public string MarginType { get; set; }

        [JsonProperty("isolatedMargin")]
        public decimal IsolatedMargin { get; set; }

        [JsonProperty("isAutoAddMargin")]
        public bool IsAutoAddMargin { get; set; }

        [JsonProperty("positionSide")]
        public string PositionSide { get; set; }

        //[JsonProperty("maxNotionalValue")]
        //public string MaxNotionalValue { get; set; }
        [JsonProperty("notionalValue")]
        public string NotionalValue { get; set; }

        [JsonProperty("isolatedWallet")]
        public string IsolatedWallet { get; set; }

        [JsonProperty("updateTime"), JsonConverter(typeof(TimestampConverter))]
        public DateTime UpdateTime { get; set; }
    }
}
