using grocery_app.Models.Entities;
using grocery_app.Models.Response;

namespace grocery_app.Models.Domains
{
    public class ProductDomain
    {
        public static Product ToDomain(ProductResponse jsonData) 
        {
            return new Product
            {
                Id = jsonData.Id,
                Name = jsonData.NameProduct,
                Description = jsonData.Description,
                Price = jsonData.Price,
                Stock = jsonData.Stock,
                Slug = jsonData.Slug
            };
        }
    }
}
