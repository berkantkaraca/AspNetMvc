
using MVC_DataTransfer.Models.Entities;


namespace MVC_DataTransfer.Data
{
    public class ProductData
    {
        public static List<Product> Products = new List<Product>
        {
            new Product{Id=1,Name = "Laptop", Price = 999.99m},
            new Product{Id=2,Name = "Smartphone", Price = 499.99m},
            new Product{Id=3,Name = "Tablet", Price = 299.99m},

        };
    }
}
