namespace grocery_app.Models.Entities
{
    public class Product
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required decimal Price { get; set; }
        public required int Stock { get; set; }
        public string? Slug { get; set; }
    }
}
