using CryptoExchange.Net.Converters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Binance.Net.Objects
{
    /// <summary>
    /// Update data about an order book for a symbol
    /// </summary>
    public class BinanceStreamContractDepth : BinanceStreamEvent
    {
        /// <summary>
        /// The symbol the update is for
        /// </summary>
        [JsonProperty("s")]
        public string Symbol { get; set; }
        /// <summary>
        /// The id of this update, can be synced with <see cref="BinanceClient.GetOrderBook"/> to update the orderbook
        /// </summary>
        [JsonProperty("U")]
        public long FirstUpdateId { get; set; }
        /// <summary>
        /// List of updated bids. If quantity is 0 the entry can be removed
        /// </summary>
        [JsonProperty("u")]
        public long LastUpdateId { get; set; }
        /// <summary>
        /// Last update Id in last stream（ie ‘u’ in last stream）
        /// </summary>
        [JsonProperty("pu")]
        public long LastUpdateIdInLastStream { get; set; }
        /// <summary>
        /// List of updated bids. If quantity is 0 the entry can be removed
        /// </summary>
        [JsonProperty("b")]
        public List<BinanceOrderBookEntry> Bids { get; set; }
        /// <summary>
        /// List of updated asks. If quantity is 0 the entry can be removed
        /// </summary>
        [JsonProperty("a")]
        public List<BinanceOrderBookEntry> Asks { get; set; }

        [JsonProperty("T"), JsonConverter(typeof(TimestampConverter))]
        public DateTime MatchTime { get; set; }
    }
}
