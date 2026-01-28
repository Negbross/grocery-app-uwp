using System.Text.Json.Serialization;

namespace grocery_app.Models.Response
{
    public class ProductResponse
    {
        [JsonPropertyName("id")]
        public required string Id { get; set; }
        [JsonPropertyName("sku")]
        public required string Sku { get; set; }
        [JsonPropertyName("name")]
        public required string NameProduct { get; set; }
        [JsonPropertyName("description")]
        public required string Description { get; set; }
        [JsonPropertyName("slug")]
        public string? Slug { get; set; }
        [JsonPropertyName("price")]
        public required decimal Price { get; set; }
        [JsonPropertyName("quantity")]
        public required int Stock {  get; set; }
    }
}
