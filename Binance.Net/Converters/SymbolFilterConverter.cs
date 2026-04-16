using Binance.Net.Objects;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace Binance.Net.Converters
{
    public class SymbolFilterConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return false;
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JObject obj = JObject.Load(reader);
            SymbolFilterType type = new SymbolFilterTypeConverter(false).ReadString(obj["filterType"].ToString());
            BinanceSymbolFilter result = null;
            switch (type)
            {
                case SymbolFilterType.LotSize:
                    result = new BinanceSymbolLotSizeFilter()
                    {
                        MaxQuantity = JsonConvert.DeserializeObject<decimal>(obj["maxQty"].ToString()),
                        MinQuantity = JsonConvert.DeserializeObject<decimal>(obj["minQty"].ToString()),
                        StepSize = JsonConvert.DeserializeObject<decimal>(obj["stepSize"].ToString())
                    };
                    break;
                case SymbolFilterType.MinNotional:
                    result = new BinanceSymbolMinNotionalFilter()
                    {
                        MinNotional = JsonConvert.DeserializeObject<decimal>(obj["notional"].ToString()),
                        
                    };
                    break;
                case SymbolFilterType.PriceFilter:
                    result = new BinanceSymbolPriceFilter()
                    {
                        MaxPrice = JsonConvert.DeserializeObject<decimal>(obj["maxPrice"].ToString()),
                        MinPrice = JsonConvert.DeserializeObject<decimal>(obj["minPrice"].ToString()),
                        TickSize = JsonConvert.DeserializeObject<decimal>(obj["tickSize"].ToString()),
                    };
                    break;
                case SymbolFilterType.MaxNumberAlogitmicalOrders:
                    result = new BinanceSymbolMaxAlgoritmicalOrdersFilter()
                    {
                        MaxNumberAlgoritmicalOrders = JsonConvert.DeserializeObject<int>(obj["limit"].ToString())
                    };
                    break;

                case SymbolFilterType.IcebergParts:
                    result = new BinanceSymbolIcebergPartsFilter()
                    {
                        Limit = JsonConvert.DeserializeObject<int>(obj["limit"].ToString())
                    };
                    break;
                    //new
                case SymbolFilterType.MarketLotSize:
                    result = new BinanceSymbolMarketLotSizeFilter()
                    {
                        minQty = JsonConvert.DeserializeObject<decimal>(obj["minQty"].ToString()),
                        maxQty = JsonConvert.DeserializeObject<decimal>(obj["maxQty"].ToString()),
                        stepSize = JsonConvert.DeserializeObject<decimal>(obj["stepSize"].ToString())
                    };
                    break;
                case SymbolFilterType.MaxNumOrders:
                    result = new BinanceSymbolMaxNumOrderFilter()
                    {
                        limit = JsonConvert.DeserializeObject<int>(obj["limit"].ToString())
                    };
                    break;
                case SymbolFilterType.PercentPrice:
                    result = new BinanceSymbolPercentPriceFilter()
                    {
                        multiplierUp = JsonConvert.DeserializeObject<float>(obj["multiplierUp"].ToString()),
                        multiplierDown = JsonConvert.DeserializeObject<float>(obj["multiplierDown"].ToString()),
                        multiplierDecimal = JsonConvert.DeserializeObject<decimal>(obj["multiplierDecimal"].ToString())
                    };
                    break;
                case SymbolFilterType.TrailingDelta:
                    result = new BinanceSymbolTrailingDeltaFilter()
                    {
                        MinTrailingAboveDelta= JsonConvert.DeserializeObject<int>(obj["minTrailingAboveDelta"].ToString()),
                        MaxTrailingAboveDelta = JsonConvert.DeserializeObject<int>(obj["maxTrailingAboveDelta"].ToString()),
                        MinTrailingBelowDelta = JsonConvert.DeserializeObject<int>(obj["minTrailingBelowDelta"].ToString()),
                        MaxTrailingBelowDelta = JsonConvert.DeserializeObject<int>(obj["maxTrailingBelowDelta"].ToString()),
                    };
                    break;
                case SymbolFilterType.PercentPriceBySide:
                    result = new BinanceSymbolPercentPriceBySideFilter()
                    {
                        
                        BidMultiplierUp = JsonConvert.DeserializeObject<int>(obj["bidMultiplierUp"].ToString()),
                        AskMultiplierUp = JsonConvert.DeserializeObject<int>(obj["askMultiplierUp"].ToString()),
                        bidMultiplierDown = JsonConvert.DeserializeObject<int>(obj["bidMultiplierDown"].ToString()),
                        AskMultiplierDown = JsonConvert.DeserializeObject<int>(obj["askMultiplierDown"].ToString()),
                        AvgPriceMins = JsonConvert.DeserializeObject<int>(obj["avgPriceMins"].ToString()),
                    };
                    break;
                //返回positionControlSide为空
                case SymbolFilterType.PositionRiskControl:
                    result = new BinanceSymbolPositionRiskControlFilter()
                    {
                       // PositionControlSide= JsonConvert.DeserializeObject<object>(obj["positionControlSide"].ToString()),
                    };
                    break;
            }
            result.FilterType = type;
            return result;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}
