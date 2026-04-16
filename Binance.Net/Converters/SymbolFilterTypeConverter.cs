using Binance.Net.Objects;
using System.Collections.Generic;
using CryptoExchange.Net.Converters;

namespace Binance.Net.Converters
{
    public class SymbolFilterTypeConverter : Enum2StringConverter<SymbolFilterType>
    {
        public SymbolFilterTypeConverter(): this(true) { }
        public SymbolFilterTypeConverter(bool quotes) : base(quotes) { }

        protected override Dictionary<SymbolFilterType, string> Mapping => new Dictionary<SymbolFilterType, string>()
        {
           { SymbolFilterType.LotSize, "LOT_SIZE" },
            {SymbolFilterType.MarketLotSize,"MARKET_LOT_SIZE" },
            { SymbolFilterType.MinNotional, "MIN_NOTIONAL" },
            { SymbolFilterType.PriceFilter, "PRICE_FILTER" },
            { SymbolFilterType.MaxNumOrders, "MAX_NUM_ORDERS" },
            { SymbolFilterType.IcebergParts, "ICEBERG_PARTS" },
            { SymbolFilterType.PercentPrice,"PERCENT_PRICE"},
            { SymbolFilterType.MaxNumberAlogitmicalOrders, "MAX_NUM_ALGO_ORDERS" },
            { SymbolFilterType.TrailingDelta, "TRAILING_DELTA" },
            { SymbolFilterType.PercentPriceBySide, "PERCENT_PRICE_BY_SIDE" },
            { SymbolFilterType.PositionRiskControl, "POSITION_RISK_CONTROL" },
        };
    }
}
