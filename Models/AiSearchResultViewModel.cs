using System.Text.Json.Serialization;

namespace Spring2026_Final_SkyPark.Models
{
    public class AiSearchResultViewModel
    {
        public string Query { get; set; } = "";
        public AiSearchFilters Filters { get; set; } = new();
        public bool ParseFailed { get; set; }
        public List<ParkingListing> Results { get; set; } = new();
    }

    public class AiSearchFilters
    {
        [JsonPropertyName("airport")]
        public string? Airport { get; set; }

        [JsonPropertyName("priceMin")]
        public decimal? PriceMin { get; set; }

        [JsonPropertyName("priceMax")]
        public decimal? PriceMax { get; set; }

        [JsonPropertyName("covered")]
        public bool? Covered { get; set; }

        [JsonPropertyName("keyword")]
        public string? Keyword { get; set; }
    }
}
