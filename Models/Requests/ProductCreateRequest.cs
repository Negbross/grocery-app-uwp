namespace grocery_app.Models.Request
{
    public class ProductCreateRequest
    {
        public string? Sku { get; set; }
        public required string Name { get; set; }
        public string? Slug { get; set; }
        public required string Description { get; set; }
        public required decimal Price { get; set; }
        public required int Stock { get; set; }
    }
}
