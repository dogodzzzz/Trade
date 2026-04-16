using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using CryptoExchange.Net.Converters;

namespace Binance.Net.Objects
{
    #region spot
    public class BinanceSpotSnapshot
    {
        public string Code { get; set; }
        public string Msg { get; set; }
        public List<SpotSnapshotVos> SnapshotVos { get; set; }
    }

    public class SpotSnapshotVos
    {
        public SpotSnapshotData Data { get; set; }
        public string Type { get; set; }
        public string UpdateTime { get; set; }
    }

    public class SpotSnapshotData
    {
        public List<SpotSnapshotBalance> Balances { get; set; }
        public decimal TotalAssetOfBtc { get; set; }
    }

    public class SpotSnapshotBalance
    {
        public string Asset { get; set; }
        public decimal Free { get; set; }
        public decimal Locked { get; set; }
    }
    #endregion

    #region margin
    public class BinanceMarginSnapshot
    {
        public string Code { get; set; }
        public string Msg { get; set; }
        public List<MarginSnapshotVos> SnapshotVos { get; set; }
    }

    public class MarginSnapshotVos
    {
        public MarginSnapshotData Data { get; set; }
        public string Type { get; set; }
        public string UpdateTime { get; set; }
    }

    public class MarginSnapshotData
    {
        public decimal MarginLevel { get; set; }
        public decimal TotalAssetOfBtc { get; set; }
        public decimal TotalLiabilityOfBtc { get; set; }
        public decimal TotalNetAssetOfBtc { get; set; }
        public List<MarginSnapshotBalance> UserAssets { get; set; }
    }

    public class MarginSnapshotBalance
    {
        public string Asset { get; set; }
        public decimal Borrowed { get; set; }
        public decimal Free { get; set; }
        public decimal Interest { get; set; }
        public decimal Locked { get; set; }
        public decimal NetAsset { get; set; }
    }
    #endregion

    #region future
    public class BinanceFutureSnapshot
    {
        public string Code { get; set; }
        public string Msg { get; set; }
        public List<FutureSnapshotVos> SnapshotVos { get; set; }
    }

    public class FutureSnapshotVos
    {
        public FutureSnapshotData Data { get; set; }
        public string Type { get; set; }
        public string UpdateTime { get; set; }
    }

    public class FutureSnapshotData
    {
        public List<FutureSnapshotBalance> Assets { get; set; }
        public List<FutureSnapshotPosition> Position { get; set; }
    }

    public class FutureSnapshotBalance
    {
        public string Asset { get; set; }
        public decimal MarginBalance { get; set; }
        public decimal WalletBalance { get; set; }
    }
    public class FutureSnapshotPosition
    {
        public decimal EntryPrice { get; set; }
        public decimal MarkPrice { get; set; }
        public decimal PositionAmt { get; set; }
        public string Symbol { get; set; }
        public decimal UnRealizedProfit { get; set; }
    }
    #endregion
}
