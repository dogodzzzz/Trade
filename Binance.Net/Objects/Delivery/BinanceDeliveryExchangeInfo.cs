using Newtonsoft.Json;
using System;
using CryptoExchange.Net.Converters;
using Binance.Net.Converters;

namespace Binance.Net.Objects
{
    public class BinanceDeliveryExchangeInfo
    {
        /// <summary>
        /// The timezone the server uses
        /// </summary>
        public string TimeZone { get; set; }
        /// <summary>
        /// The current server time
        /// </summary>
        [JsonConverter(typeof(TimestampConverter))]
        public DateTime ServerTime { get; set; }
        /// <summary>
        /// The rate limits used
        /// </summary>
        public BinanceRateLimit[] RateLimits { get; set; }
        /// <summary>
        /// All symbols supported
        /// </summary>
        public DeliverySymbol[] Symbols { get; set; }

        public object[] ExchangeFilters { get; set; }
    }

    public class DeliverySymbol
    {
        /// <summary>
        /// The symbol
        /// </summary>
        [JsonProperty("symbol")]
        public string Symbol { get; set; }

        public string Pair { get; set; }

        public string ContractType { get; set; }

        public string DeliveryDate { get; set; }

        public string OnboardDate { get; set; }

        public string ContractStatus { get; set; }

        public decimal ContractSize { get; set; }

        public string MarginAsset { get; set; }

        public decimal MaintMarginPercent { get; set; }

        public decimal RequiredMarginPercent { get; set; }

        public decimal PricePrecision { get; set; }

        public object TimeInForce { get; set; }

        public decimal QuantityPrecision { get; set; }
        
        /// <summary>
        /// The base asset
        /// </summary>
        public string BaseAsset { get; set; }
        /// <summary>
        /// The precision of the base asset
        /// </summary>
        public string BaseAssetPrecision { get; set; }
        /// <summary>
        /// The quote asset
        /// </summary>
        public string QuoteAsset { get; set; }
        /// <summary>
        /// The precision of the quote asset
        /// </summary>
        [JsonProperty("quotePrecision")]
        public string QuoteAssetPrecision { get; set; }
        /// <summary>
        /// Ignore
        /// </summary>
        public decimal EqualQtyPrecision { get; set; }
        public decimal MaxMoveOrderLimit { get; set; }
        /// <summary>
        /// 开启"priceProtect"的条件订单的触发阈值
        /// </summary>
        public string TriggerProtect { get; set; }
        /// <summary>
        /// 标的类型
        /// </summary>
        public string UnderlyingType { get; set; }
        /// <summary>
        /// 标的物子类型
        /// </summary>
        public object UnderlyingSubType { get; set; }
        /// <summary>
        /// Allowed order types
        /// </summary>
        public string[] OrderTypes { get; set; }
        /// <summary>
        /// Filters for order on this symbol
        /// </summary>
        public object Filters { get; set; }
        public string LiquidationFee { get; set; }
        public string MarketTakeBound { get; set; }

    }

}
