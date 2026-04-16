using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using CryptoExchange.Net.Converters;
using Binance.Net.Converters;

namespace Binance.Net.Objects
{
    /// <summary>
    /// Information about an account
    /// </summary>
    public class BinanceContractAccountInfo
    {
        [JsonProperty("a"),JsonConverter(typeof(ContractAccountInfoConverter))]
        public BinanceContractAccountData AccountData { get; set; }
    }


   

    
}
