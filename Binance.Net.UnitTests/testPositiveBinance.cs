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
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Binance.Net.UnitTests
{
    class testPositiveBinance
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
                ApiCredentials = new ApiCredentials("7iTvwtanRn0DmajQoS4444444444448NMRI3cVHeksE",
                    "ulK1GFh7wmLP7XILzNEixJ44444444444444444444ZuQSyDbr"),
                AutoTimestamp = true,
                RateLimiters = limiters,
                BaseAddress = "https://fapi.binance.com",
            });


            string symbol = "BTCUSD_200925";
            var timestamp = client.GetDeliveryServerTime(true);

            //var symbolInfo = client.GetDeliveryExchangeInfo();

            //var depth = client.GetDeliveryDepth(symbol, 1000);

            //var account = client.GetDeliveryAccountInfo();

            //var position = client.GetDeliveryPositionInfo(pair:"BTCUSD");

            //var placeResult = client.PlaceDeliveryOrder(symbol, OrderSide.Sell, ContractOrderType.Limit, 1m, $"x-88BJPvOz{6765566}", 9000, ContractTimeInForce.GoodTillCancel);

            //var cancelOrder = client.CancelDeliveryOrder(symbol, placeResult.Data.OrderId);

            //var order = client.QueryDeliveryOrder(symbol, placeResult.Data.OrderId);

            //Console.ReadLine();


            //var socketClient = new BinanceSocketClient(new BinanceSocketClientOptions
            //{
            //ApiCredentials = new ApiCredentials("7iTvwtanRn0D333333333333333RI3cVHeksE",
            //    "ulK1GFh7wmLP7XILzNEixJ6BQCky333333333333333333333NekZuQSyDbr"),
            //    WebsocketVersion = "v1",
            //    ActiveLastChance = false,
            //    LogHeadDescription = "Binance",

            //    BaseAddress = "wss://dstream.binance.com/ws/",
            //    BaseSocketCombinedAddress = "wss://dstream.binance.com/",
            //});

            //var bookticker = socketClient.SubscribeToDeliveryBookTickerStream(symbol, data =>
            //{
            //    Log.Information("Receive data {0} - {1} - {2} - {3}", data.Bid, data.BidVolume, data.Ask, data.AskVolume);
            //});

            //var book = socketClient.SubscribeToDeliveryDepthStream(symbol, ContractDepthEndpoint.Depth100msStreamEndpoint, (obj) =>
            //{

            //});

            //var socketId = socketClient.SubscribeToDeliveryAggregatedTradesStream(new string[] { symbol }, b =>
            //{
            //    Log.Information("Subscribe receive Trades : {0}", b.Quantity);
            //});


            //var usResult = client.StartDeliveryUserStream();
            //_listenKey = usResult.Data.ListenKey;
            //socketClient.SubscribeToDeliveryUserStream(_listenKey,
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
