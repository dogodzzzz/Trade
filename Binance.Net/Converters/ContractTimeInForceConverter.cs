using System.Collections.Generic;
using Binance.Net.Objects;
using CryptoExchange.Net.Converters;

namespace Binance.Net.Converters
{
    public class ContractTimeInForceConverter : Enum2StringConverter<ContractTimeInForce>
    {
        public ContractTimeInForceConverter(): this(true) { }
        public ContractTimeInForceConverter(bool quotes) : base(quotes) { }

        protected override Dictionary<ContractTimeInForce, string> Mapping => new Dictionary<ContractTimeInForce, string>()
        {
            { ContractTimeInForce.GoodTillCancel, "GTC" },
            { ContractTimeInForce.ImmediateOrCancel, "IOC" },
            { ContractTimeInForce.FillOrKill, "FOK" },
            { ContractTimeInForce.GoodTillExchange, "GTX" },
        };
    }
}
