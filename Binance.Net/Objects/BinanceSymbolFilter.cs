using Binance.Net.Converters;
using Newtonsoft.Json;

namespace Binance.Net.Objects
{
    /// <summary>
    /// A filter for order placed on a symbol. Can be either a <see cref="BinanceSymbolPriceFilter"/>, <see cref="BinanceSymbolLotSizeFilter"/>, <see cref="BinanceSymbolMinNotionalFilter"/>, <see cref="BinanceSymbolMaxAlgoritmicalOrdersFilter"/> or <see cref="BinanceSymbolIcebergPartsFilter"/>
    /// </summary>
    [JsonConverter(typeof(SymbolFilterConverter))]
    public class BinanceSymbolFilter
    {
        /// <summary>
        /// The type of this filter
        /// </summary>
        public SymbolFilterType FilterType { get; set; }
    }

    public class BinanceSymbolPriceFilter: BinanceSymbolFilter
    {
        /// <summary>
        /// The minimal price the order can be for
        /// </summary>
        public decimal MinPrice { get; set; }
        /// <summary>
        /// The max price the order can be for
        /// </summary>
        public decimal MaxPrice { get; set; }
        /// <summary>
        /// The tick size of the price. The price can not have more precision as this and can only be incremented in steps of this.
        /// </summary>
        public decimal TickSize { get; set; }
    }

    public class BinanceSymbolLotSizeFilter : BinanceSymbolFilter
    {
        /// <summary>
        /// The minimal quantity of an order
        /// </summary>
        public decimal MinQuantity { get; set; }
        /// <summary>
        /// The maximum quantity of an order
        /// </summary>
        public decimal MaxQuantity { get; set; }
        /// <summary>
        /// The tick size of the quantity. The quantity can not have more precision as this and can only be incremented in steps of this.
        /// </summary>
        public decimal StepSize { get; set; }
    }

    public class BinanceSymbolMinNotionalFilter : BinanceSymbolFilter
    {
        /// <summary>
        /// The minimal total size of an order. This is calculated by Price * Quantity.
        /// </summary>
        public decimal MinNotional { get; set; }
    }

    public class BinanceSymbolMaxAlgoritmicalOrdersFilter : BinanceSymbolFilter
    {
        /// <summary>
        /// The max number of algoritmical orders for this symbol
        /// </summary>
        public int MaxNumberAlgoritmicalOrders { get; set; }
    }

    public class BinanceSymbolIcebergPartsFilter : BinanceSymbolFilter
    {
        /// <summary>
        /// The max parts of an iceberg order for this symbol.
        /// </summary>
        public int Limit { get; set; }
    }

    //新增 2025.11.20
    public class BinanceSymbolPercentPriceFilter : BinanceSymbolFilter
    {
        public float multiplierUp { get; set; }
        public float multiplierDown { get; set; }
        public decimal multiplierDecimal { get; set; }
    }
    public class BinanceSymbolMarketLotSizeFilter : BinanceSymbolFilter
    {
        /// <summary>
        /// The minimal quantity of a market order
        /// </summary>
        public decimal minQty { get; set; }
        /// <summary>
        /// The maximum quantity of a market order
        /// </summary>
        public decimal maxQty { get; set; }
        /// <summary>
        /// The tick size of the quantity. The quantity can not have more precision as this and can only be incremented in steps of this.
        /// </summary>
        public decimal stepSize { get; set; }
    }
    public class BinanceSymbolMaxNumOrderFilter : BinanceSymbolFilter
    {
        /// <summary>
        /// The max parts of an iceberg order for this symbol.
        /// </summary>
        public int limit { get; set; }
    }
    public class BinanceSymbolTrailingDeltaFilter : BinanceSymbolFilter
    {

        /// <summary>
        /// The max parts of an iceberg order for this symbol.
        /// </summary>
        public int MinTrailingAboveDelta { get; set; }
        public int MaxTrailingAboveDelta { get; set; }
        public int MinTrailingBelowDelta { get; set; }
        public int MaxTrailingBelowDelta { get; set; }

    }
    public class BinanceSymbolPercentPriceBySideFilter : BinanceSymbolFilter
    {

    
        /// <summary>
        /// The max parts of an iceberg order for this symbol.
        /// </summary>
        public float BidMultiplierUp { get; set; }
        public float AskMultiplierUp { get; set; }
        public float AskMultiplierDown { get; set; }
        public float bidMultiplierDown { get; set; }
        public float AvgPriceMins { get; set; }

    }
    public class BinanceSymbolPositionRiskControlFilter : BinanceSymbolFilter
    {


        /// <summary>
        /// The max parts of an iceberg order for this symbol.
        /// </summary>
        public object PositionControlSide { get; set; }

    }

}
