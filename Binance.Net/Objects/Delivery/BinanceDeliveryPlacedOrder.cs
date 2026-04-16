using Binance.Net.Converters;
using CryptoExchange.Net.Converters;
using Newtonsoft.Json;
using System;

namespace Binance.Net.Objects
{
    /// <summary>
    /// The result of placing a new order
    /// </summary>
    public class BinanceDeliveryPlacedOrder
    {
        /// <summary>
        /// The order id as assigned by Binance
        /// </summary>
        public long OrderId { get; set; }

        /// <summary>
        /// The symbol the order is for
        /// </summary>
        public string Symbol { get; set; }

        public string Pair { get; set; }

        /// <summary>
        /// The current status of the order
        /// </summary>
        [JsonConverter(typeof(OrderStatusConverter))]
        public OrderStatus Status { get; set; }

        /// <summary>
        /// The order id as assigned by the client
        /// </summary>
        public string ClientOrderId { get; set; }
        /// <summary>
        /// The price of the order
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// The original quantity of the order
        /// </summary>
        [JsonProperty("origQty")]
        public decimal OriginalQuantity { get; set; }
        /// <summary>
        /// The quantity of the order that is executed
        /// </summary>
        [JsonProperty("executedQty")]
        public decimal ExecutedQuantity { get; set; }

        [JsonProperty("cumQty")]
        public decimal CumQty { get; set; }

        [JsonProperty("cumBase")]
        public decimal CumBase { get; set; }
        /// <summary>
        /// For what time the order lasts
        /// </summary>
        [JsonConverter(typeof(ContractTimeInForceConverter))]
        public ContractTimeInForce TimeInForce { get; set; }
        /// <summary>
        /// The type of the order
        /// </summary>
        [JsonConverter(typeof(ContractOrderTpeConverter))]
        public ContractOrderType Type { get; set; }

        public bool ReduceOnly { get; set; }

        /// <summary>
        /// The side of the order
        /// </summary>
        [JsonConverter(typeof(OrderSideConverter))]
        public OrderSide Side { get; set; }
        /// <summary>
        /// The stop Price of the order
        /// </summary>
        public decimal StopPrice { get; set; }
        /// <summary>
        /// The time the order was placed
        /// </summary>
        [JsonConverter(typeof(TimestampConverter))]
        public DateTime UpdateTime { get; set; }

        [JsonProperty("workingType")]
        public string WorkingType { get; set; }

        [JsonProperty("origType")]
        public string OrigType { get; set; }

        [JsonProperty("avgPrice")]
        public decimal AvgPrice { get; set; }

        [JsonProperty("positionSide")]
        public string PositionSide { get; set; }

        [JsonProperty("closePosition")]
        public bool ClosePosition { get; set; }

        public bool PriceProtect { get; set; }
    }
}
