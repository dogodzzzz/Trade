using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Attributes;

namespace Binance.Net.Objects
{
    /// <summary>
    /// Information about an account
    /// </summary>
    public class BinanceContractRestAccountInfo
    {
        [JsonProperty("feeTier")]
        public decimal FeeTier { get; set; }

        [JsonProperty("canTrade")]
        public bool CanTrade { get; set; }

        [JsonProperty("canDeposit")]
        public bool CanDeposit { get; set; }

        [JsonProperty("canWithdraw")]
        public bool CanWithdraw { get; set; }

        [JsonProperty("updateTime"), JsonConverter(typeof(TimestampConverter))]
        public DateTime UpdateTime { get; set; }

        [JsonProperty("totalInitialMargin")]
        public decimal TotalInitialMargin { get; set; }

        [JsonProperty("totalMaintMargin")]
        public decimal TotalMaintMargin { get; set; }

        [JsonProperty("totalWalletBalance")]
        public decimal TotalWalletBalance { get; set; }

        [JsonProperty("totalUnrealizedProfit")]
        public decimal TotalUnrealizedProfit { get; set; }

        [JsonProperty("totalMarginBalance")]
        public decimal TotalMarginBalance { get; set; }

        [JsonProperty("totalPositionInitialMargin")]
        public decimal TotalPositionInitialMargin { get; set; }

        [JsonProperty("totalOpenOrderInitialMargin")]
        public decimal TotalOpenOrderInitialMargin { get; set; }

        [JsonProperty("maxWithdrawAmount"), JsonOptionalProperty]
        public decimal MaxWithdrawAmount { get; set; }

        [JsonProperty("assets")]
        public List<BinanceContractRestBalance> Balances { get; set; }


        [JsonProperty("positions")]
        public List<BinanceRestPosition> Positions { get; set; }

        [JsonProperty("totalCrossWalletBalance"), JsonOptionalProperty]
        public decimal totalCrossWalletBalance { get; set; }

        [JsonProperty("totalCrossUnPnl"), JsonOptionalProperty]
        public decimal totalCrossUnPnl { get; set; }

        [JsonProperty("availableBalance")]
        public decimal availableBalance { get; set; }
    }

    /// <summary>
    /// Information about an asset balance
    /// </summary>
    public class BinanceContractRestBalance
    {
        /// <summary>
        /// 币种
        /// </summary>
        [JsonProperty("asset")]
        public string Asset { get; set; }

        /// <summary>
        /// 钱包余额
        /// </summary>
        [JsonProperty("walletBalance")]
        public decimal WalletBalance { get; set; }

        /// <summary>
        /// 未实现盈亏
        /// </summary>
        [JsonProperty("unrealizedProfit")]
        public decimal UnrealizedProfit { get; set; }

        /// <summary>
        /// 保证金余额=钱包余额+未实现盈亏
        /// </summary>
        [JsonProperty("marginBalance")]
        public decimal MarginBalance { get; set; }

        /// <summary>
        /// 维持保证金
        /// </summary>
        [JsonProperty("maintMargin")]
        public decimal MaintMargin { get; set; }

        /// <summary>
        /// 仓位保证金
        /// </summary>
        [JsonProperty("initialMargin")]
        public decimal InitialMargin { get; set; }

        /// <summary>
        /// 仓位保证金
        /// </summary>
        [JsonProperty("positionInitialMargin")]
        public decimal PositionInitialMargin { get; set; }

        /// <summary>
        /// 委托保证金
        /// </summary>
        [JsonProperty("openOrderInitialMargin")]
        public decimal OpenOrderInitialMargin { get; set; }

        /// <summary>
        /// 可用余额=保证金余额-仓位保证金-委托保证金
        /// </summary>
        [JsonProperty("maxWithdrawAmount")]
        public decimal MaxWithdrawAmount { get; set; }

    }

    public class BinanceRestPosition
    {
        /// <summary>
        /// 币对
        /// </summary>
        [JsonProperty("symbol")]
        public string Symbol { get; set; }

        /// <summary>
        /// 仓位保证金
        /// </summary>
        [JsonProperty("initialMargin")]
        public decimal InitialMargin { get; set; }

        /// <summary>
        /// 维持保证金
        /// </summary>
        [JsonProperty("maintMargin")]
        public decimal MaintMargin { get; set; }

        /// <summary>
        /// 未实现盈亏
        /// </summary>
        [JsonProperty("unrealizedProfit")]
        public decimal UnrealizedProfit { get; set; }

        /// <summary>
        /// 仓位保证金
        /// </summary>
        [JsonProperty("positionInitialMargin")]
        public decimal PositionInitialMargin { get; set; }

        /// <summary>
        /// 委托保证金
        /// </summary>
        [JsonProperty("openOrderInitialMargin")]
        public decimal OpenOrderInitialMargin { get; set; }
    }
}
