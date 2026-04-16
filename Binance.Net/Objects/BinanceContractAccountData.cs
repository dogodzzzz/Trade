using System;
using System.Collections.Generic;
using System.Text;

namespace Binance.Net.Objects
{
    public class BinanceContractAccountData
    {
        /// <summary>
        /// List of assets with their current balances
        /// </summary>
        public List<BinanceContractBalance> Balances { get; set; } = new List<BinanceContractBalance>();
        /// <summary>
        /// 仓位信息
        /// </summary>
        public List<BinancePosition> Positions { get; set; } = new List<BinancePosition>();
    }
}
