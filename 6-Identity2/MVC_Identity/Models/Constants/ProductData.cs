using MVC_Identity.Models.Entities;

namespace MVC_Identity.Models.Constants
{
    public static class ProductData
    {
        public static List<Product> Products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "Tv",
                Price = 5000,
                Description="Led Tv",
                SupplierName = "Samsung",
                ImageUrl = "null",
                PriceWithVAT = 0.2m,
                CategoryId=1
            },
            new Product
            {
                Id = 2,
                Name = "Laptop",
                Price = 10000,
                Description="Oyun Bilgisayarı",
                SupplierName = "Monster",
                ImageUrl = "null",
                PriceWithVAT = 0.1m,
                CategoryId = 1
            },
            new Product
            {
                Id = 3,
                Name = "Iphone",
                Price = 7500,
                Description="Iphone 17 Plus",
                SupplierName = "Apple",
                ImageUrl = "null",
                PriceWithVAT = 0.3m,
                CategoryId=1
            },
            new Product
            {
                Id = 4,
                Name = "Klavye",
                Price = 350,
                Description="RGB ışıklı",
                SupplierName = "Logitech",
                ImageUrl = "null",
                PriceWithVAT = 0.1m,
                CategoryId=1
            },
            new Product
            {
                Id = 5,
                Name = "Mouse",
                Price = 500,
                Description="Kablosuz mouse",
                SupplierName = "Logitech",
                ImageUrl = "null",
                PriceWithVAT = 0.1m,
                CategoryId=1
            },
            new Product
            {
                Id = 6,
                Name = "Screen",
                Price = 750,
                Description="Monitor",
                SupplierName = "Samsung",
                ImageUrl = "null",
                PriceWithVAT = 0.2m,
                CategoryId=1
            },
        };
    }
}
