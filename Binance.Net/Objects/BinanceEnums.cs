using System.ComponentModel;

namespace Binance.Net.Objects
{
    public enum SymbolType
    {
        Spot
    }

    /// <summary>
    /// The status of an order
    /// </summary>
    public enum OrderStatus
    {
        /// <summary>
        /// Order is new
        /// </summary>
        New,
        /// <summary>
        /// Order is partly filled, still has quantity left to fill
        /// </summary>
        PartiallyFilled,
        /// <summary>
        /// The order has been filled and completed
        /// </summary>
        Filled,
        /// <summary>
        /// The order has been canceled
        /// </summary>
        Canceled,
        /// <summary>
        /// The order is in the process of being canceled
        /// </summary>
        PendingCancel,
        /// <summary>
        /// The order has been rejected
        /// </summary>
        Rejected,
        /// <summary>
        /// The order has expired
        /// </summary>
        Expired
    }

    public enum SymbolStatus
    {
        PreTrading,
        Trading,
        PostTrading,
        EndOfDay,
        Halt,
        AuctionMatch,
        Break,
        //new

        PendingTrading,
        PreDelivering,
        Delivering,
        Delivered,
        PreSettle,
        Setting,
        Close,
    }

    /// <summary>
    /// The type of an order
    /// </summary>
    public enum OrderType
    {
        /// <summary>
        /// Limit orders will be placed at a specific price. If the price isn't available in the order book for that asset the order will be added in the order book for someone to fill.
        /// </summary>
        Limit,
        /// <summary>
        /// Market order will be placed without a price. The order will be executed at the best price available at that time in the order book.
        /// </summary>
        Market,
        StopLoss,
        StopLossLimit,
        TakeProfit,
        TakeProfitLimit,
        LimitMaker,
        //新增
        //止损单
        Stop,
        //止损市价单
        StopMarket,
        //止盈暑市价单
        TakeProfitMarket,
        //跟踪止损市价单
        TrailingStopMarket

    }

    /// <summary>
    /// The side of an order
    /// </summary>
    public enum OrderSide
    {
        Buy,
        Sell
    }

    /// <summary>
    /// The time the order will be active for
    /// </summary>
    public enum TimeInForce
    {
        /// <summary>
        /// GoodTillCancel orders will stay active until they are filled or canceled
        /// </summary>
        GoodTillCancel,
        /// <summary>
        /// ImmediateOrCancel orders have to be filled upon placing or will be automatically canceled
        /// </summary>
        ImmediateOrCancel,
        FillOrKill
    }

    /// <summary>
    /// The type of execution
    /// </summary>
    public enum ExecutionType
    {
        New,
        Canceled,
        Replaced,
        Rejected,
        Trade,
        Expired
    }

    /// <summary>
    /// The reason the order was rejected
    /// </summary>
    public enum OrderRejectReason
    {
        None,
        UnknownInstrument,
        MarketClosed,
        PriceQuantityExceedsHardLimits,
        UnknownOrder,
        DuplicateOrder,
        UnknownAccount,
        InsufficientBalance,
        AccountInactive,
        AccountCannotSettle
    }

    /// <summary>
    /// The interval for the kline
    /// </summary>
    public enum KlineInterval
    {
        OneMinute,
        ThreeMinute,
        FiveMinute,
        FifteenMinute,
        ThirtyMinute,
        OneHour,
        TwoHour,
        FourHour,
        SixHour,
        EightHour,
        TwelveHour,
        OneDay,
        ThreeDay,
        OneWeek,
        OneMonth
    }    

    /// <summary>
    /// The status of a withdrawal
    /// </summary>
    public enum WithdrawalStatus
    {
        /// <summary>
        /// Email has been send
        /// </summary>
        EmailSend,
        /// <summary>
        /// Withdrawal has been canceled
        /// </summary>
        Canceled,
        /// <summary>
        /// Withdrawal is awaiting approval
        /// </summary>
        AwaitingApproval,
        /// <summary>
        /// Withdrawal has been rejected
        /// </summary>
        Rejected,
        /// <summary>
        /// Withdrawal is processing
        /// </summary>
        Proccessing,
        /// <summary>
        /// Withdrawal has failed
        /// </summary>
        Failure,
        /// <summary>
        /// Withdrawal has been processed
        /// </summary>
        Completed
    }

    /// <summary>
    /// The status of a deposit
    /// </summary>
    public enum DepositStatus
    {
        Pending,
        Success
    }

    public enum RateLimitInterval
    {
        Second,
        Minute,
        Day
    }

    public enum RateLimitType
    {
        RequestWeight,
        Orders
    }

    public enum SymbolFilterType
    {
        PriceFilter,
        LotSize,
        MinNotional,
        MaxNumberAlogitmicalOrders,
        IcebergParts,

        MarketLotSize,
        PercentPrice,
        MaxNumOrders, 
        TrailingDelta,
        PercentPriceBySide,
        ///fapi/v1/exchangeInfo返回的PositionRiskControl，github也找不到
        ///https://github.com/binance/binance-spot-api-docs/blob/master/filters_CN.md
        PositionRiskControl,
    }

    public enum OrderResponseType
    {
        Acknowledge,
        Result,
        Full
    }

    public enum TradeRulesBehaviour
    {
        None,
        ThrowError,
        AutoComply
    }

    public enum ReconnectBehaviour
    {
        NoReconnect,
        AutoReconnect
    }

    public enum SystemStatus
    {
        Normal,
        Maintenance
    }

    public enum ContractOrderType
    {
        Limit,
        Market,
        Stop,
    }

    public enum ContractTimeInForce
    {
        /// <summary>
        /// 成交为止
        /// </summary>
        GoodTillCancel,
        /// <summary>
        /// 无法立即成交(吃单)的部分就撤销
        /// </summary>
        ImmediateOrCancel,
        /// <summary>
        ///  无法全部立即成交就撤销
        /// </summary>
        FillOrKill,
        /// <summary>
        /// 无法成为挂单方就撤销
        /// </summary>
        GoodTillExchange,
    }
    public enum ContractDepthEndpoint
    {
        /// <summary>
        /// 250ms
        /// </summary>
        [Description("")]
        DepthStreamEndpoint,

        [Description("@0ms")]
        Depth0msStreamEndpoint,

        [Description("@100ms")]
        Depth100msStreamEndpoint,

        [Description("@500ms")]
        Depth500msStreamEndpoint,
    }

    public enum TransferType
    {
        /// <summary>
        /// 1: 现货账户向永续合约账户划转
        /// </summary>
        SpotToSwap = 1,
        /// <summary>
        /// 永续合约账户向现货账户划转
        /// </summary>
        SwapToSpot = 2,
        /// <summary>
        /// 3: 现货账户向交割合约账户划转
        /// </summary>
        SpotToDelivery = 3,
        /// <summary>
        /// 4: 交割合约账户向现货账户划转
        /// </summary>
        DeliveryToSpot = 4,
    }

}
