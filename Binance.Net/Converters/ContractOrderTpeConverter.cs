using System.Collections.Generic;
using Binance.Net.Objects;
using CryptoExchange.Net.Converters;

namespace Binance.Net.Converters
{
    public class ContractOrderTpeConverter : Enum2StringConverter<ContractOrderType>
    {
        public ContractOrderTpeConverter(): this(true) { }
        public ContractOrderTpeConverter(bool quotes) : base(quotes) { }

        protected override Dictionary<ContractOrderType, string> Mapping => new Dictionary<ContractOrderType, string>()
        {
            { ContractOrderType.Limit, "LIMIT" },
            { ContractOrderType.Market, "MARKET" },
            { ContractOrderType.Stop, "STOP" },
        };
    }
}
