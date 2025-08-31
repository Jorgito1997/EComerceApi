using System.Text.Json.Serialization;

namespace Application.MainModule.Common.Models.TradingView
{
    public class TvSymbolType
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("value")]
        public string Value { get; set; }
    }
}