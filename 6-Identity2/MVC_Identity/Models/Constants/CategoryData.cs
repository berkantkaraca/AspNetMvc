using MVC_Identity.Models.Entities;

namespace MVC_Identity.Models.Constants
{
    public static class CategoryData
    {

        public static List<Category> Categories = new List<Category>
        {
            new Category
            {
                Id=1,
                Name="Elektronik Ürünler",
                Description="Bütün elektronik ürünlerin kategorisi"
            }
        };
    }
}
