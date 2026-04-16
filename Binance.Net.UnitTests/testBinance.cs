using Binance.Net.Objects;
using CryptoExchange.Net.Authentication;
using CryptoExchange.Net.RateLimiter;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Serilog;
using Serilog.Events;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.WebSockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Binance.Net.UnitTests
{
    class testBinance
    {
        private static void InitWebsocketLogging()
        {
            var executingDir = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            var logPath = Path.Combine(executingDir, "log", "websocket.log");
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Verbose()
                .Enrich.WithThreadId()
                .WriteTo.Async(a => a.File(logPath,
                    LogEventLevel.Verbose,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] [{ThreadId:00}] {Message:lj}{NewLine}{Exception}",
                    fileSizeLimitBytes: 20971520,
                    rollOnFileSizeLimit: true,
                    rollingInterval: RollingInterval.Day,
                    shared: true))
                .WriteTo.ColoredConsole(LogEventLevel.Information,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3} {Message}{NewLine}{Exception}")
                .CreateLogger();
        }

        //public static async void Listen()
        //{
        //    throw new WebSocketException("Listen error");
        //}
        private static Timer hbTimer;
        private static int HEARTBEAT_INTERVAL = 30 * 60 * 1000;
        private static BinanceClient client;
        private static string _listenKey;

        
        static void Main(string[] args)
        {
            hbTimer = new Timer(HeartBeat, null, 0, HEARTBEAT_INTERVAL);
          
            InitWebsocketLogging();

            List<IRateLimiter> limiters = new List<IRateLimiter>();
            limiters.Add(new RateLimiterTotal(10, new TimeSpan(0, 0, 1)));
            client = new BinanceClient(new BinanceClientOptions
            {
                ApiCredentials = new ApiCredentials("CyyN6HsqJ54WYx7VbP1ywUZzE8jY5OrKTuh0blvjXEOsgZ1EEAXj2eAfqXEPmDSR",
                    "Y3QQBCpDrGnwxiUVvyLPFQdZImky8dQvgDFfcbFlmBJkrJSbw8CixRrEfkxiRuOh"),
                AutoTimestamp = true,
                RateLimiters = limiters,
                BaseAddress = "https://fapi.binance.com",
                //BaseAddress = "https://dapi.binance.com",
                //BaseAddress = "https://api.binance.com",
                //BaseAddress = "https://testnet.binancefuture.com",
            });
            //client.GetServerTime();
            Log.Information(client.GetContractExchangeInfo().Data.Symbols.Length.ToString());
            var timestamp = client.GetContractServerTimeAsync(true);
            
            //var position = client.GetPositionInfoV2();
            //var account = client.GetContractAccountInfoV2();
            //var fund_rate = client.GetDeliveryFundRate("BNBUSD_PERP");
            //var res = fund_rate.Data[fund_rate.Data.Length - 1].FundingRate;

            //var res = client.GetIfNewUserAsync();
            string symbol = "BNBUSD_PERP";

            //string clientId11 = $"XJSLA00";
            //var res11 = client.PlaceDeliveryOrderAsync(symbol, OrderSide.Buy, ContractOrderType.Limit, 1m, clientId11, 500, ContractTimeInForce.GoodTillCancel);
            //Console.WriteLine(res11.Result.Error?.Code);
            //var res211 = client.CancelDeliveryOrderAsync(symbol, origClientOrderId: clientId11);
            //int count = 0;
            //for (int i = 0; i < 200; i++)
            //{
            //    Task.Run(() => {
            //        count++;
            //        string clientId = $"XJSLAA{count}";
            //        Console.WriteLine(clientId);
            //        var res = client.PlaceDeliveryOrderAsync(symbol, OrderSide.Buy, ContractOrderType.Limit, 1m, clientId, 500, ContractTimeInForce.GoodTillCancel);

            //        Console.WriteLine(res.Result.Error?.Code);

            //        var res2 = client.CancelDeliveryOrderAsync(symbol, origClientOrderId: clientId);
            //    });
            //    Thread.Sleep(10);
            //}

            //while(true)
            //{
            //    var res = client.GetFutureAccountSnapshot();
            //    Console.WriteLine(res.Error?.Code);
            //}
            Console.ReadLine();

            //var result = client.GetBrokerStatus("88BJPvOz");

            //var timestamp = client.GetServerTimeAsync(true);

            //var kline = client.GetFutureKlines("BTCUSDT", KlineInterval.OneMinute, 240);
            //for(int i = 0; i < 1000; i++)
            //{
            //    var pricedata = client.GetContractPrice("BTCUSDT");
            //    Log.Information("price : {0}", pricedata.Data.Price);
            //    Thread.Sleep(300);
            //}

            //var depth = client.GetContractDepth("ETHUSDT",100);

            //var account = client.GetContractAccountInfo();

            //var position = client.GetPositionInfo();

            //现货的ID ： YIJUO3EW
            //期货的ID： 88BJPvOz

            //var placeResult = client.PlaceContractOrder("BTCUSDT", OrderSide.Buy, ContractOrderType.Limit, 0.1m, $"x-88BJPvOz{6765566}", 9000, ContractTimeInForce.GoodTillCancel);
            //var placeResult1 = client.PlaceContractOrder("BTCUSDT", OrderSide.Sell, ContractOrderType.Limit, 0.1m, $"x-88BJPvOz{6765566}", 8000, ContractTimeInForce.GoodTillCancel);


            //var place = client.PlaceOrder("BTCUSDT", OrderSide.Buy, OrderType.Limit, 0.02m, $"x-YIJUO3EW{6765566}", 9000m, TimeInForce.GoodTillCancel);
            //var place1 = client.PlaceOrder("BTCUSDT", OrderSide.Sell, OrderType.Limit, 0.01998m, $"x-YIJUO3EW{6765566}", 8000m, TimeInForce.GoodTillCancel);

            //var placeResult1 = client.PlaceContractOrder("ETHUSDT", OrderSide.Buy, ContractOrderType.Limit, 32.4m, "1332132", 210m, ContractTimeInForce.GoodTillCancel);

            //var order = client.QueryContractOrder("ETHUSDT", placeResult.Data.OrderId);

            //var cancelOrder = client.CancelContractOrder("ETHUSDT", placeResult.Data.OrderId);

            Console.ReadLine();


            //int i = 0;
            //while (i < 10)
            //{
            //    var timestamp = client.GetServerTime(true);
            //    Console.WriteLine(timestamp.Data);
            //    i++;
            //}
            //var callResult0 = client.PlaceOrder("BCHABCBTC", OrderSide.Buy, OrderType.Limit, 0.05m, "123456", 0.02m, TimeInForce.GoodTillCancel);

            //var callResult1 = client.CancelOrder("BTCUSDT", 607789660);
            //var callResult2 = client.GetAllOrders("ETHUSDT");
            //var callResult3 = client.GetExchangeInfo();
            //var callResult4 = client.GetAccountStatus();
            //var callResult4 = client.GetSystemStatus();
            //var callResult5 = client.GetOpenOrders("ETHUSDT");
            //var callResult5 = client.GetAllOrders("ETHUSDT");


            //var callResult = client.StartUserStream();
            //if (!callResult.Success)
            //{
            //    return;
            //}
            //var listenKey = callResult.Data?.ListenKey;

            var socketClient = new BinanceSocketClient(new BinanceSocketClientOptions
            {
                ApiCredentials = new ApiCredentials("SAkjz42ShhFa44444444oqTgU6AUM3PTOJsrvJrE",
                       "3urbDQmSrAv04EXe8333333333333333333vtCQ3togn"),
                WebsocketVersion = "v1",
                //BaseAddress = "wss://fstream.binance.com",
                //BaseAddress = "wss://testnet.binancefuture.com/ws/",
                //BaseSocketCombinedAddress = "wss://testnet.binancefuture.com/",

                BaseAddress = "wss://fstream.binance.com/ws/",
                BaseSocketCombinedAddress = "wss://fstream.binance.com/",
            });

            //var bookticker = socketclient.subscribetocontractbooktickerstream("btcusdt", data =>
            //{
            //    log.information("receive data {0} - {1} - {2} - {3}", data.bid, data.bidvolume, data.ask, data.askvolume);
            //});

            var socketId = socketClient.SubscribeToContractAggregatedTradesStream(new string[] { "BTCUSDT" }, b =>
             {
                 Log.Information("Subscribe receive Trades : {0}", b.Quantity);
             });

            //var usResult = client.StartContractUserStream();
            //_listenKey = usResult.Data.ListenKey;
            //socketClient.SubscribeToContractUserStream(_listenKey,
            //    (data) =>
            //    {
            //        Log.Information("{0}", data);
            //    },
            //    (obj) =>
            //    {
            //        Log.Information("{0}", obj);
            //    });

            Console.ReadLine();
            return;
        }

        private static void HeartBeat(object state)
        {
            client?.KeepAliveContractUserStream();
        }
    }
}
