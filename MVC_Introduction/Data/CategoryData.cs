using MVC_Introduction.Models.Entities;

namespace MVC_Introduction.Data
{
    public class CategoryData
    {
        public static List<Category> Categories = new List<Category>
        {
            new Category{ID=1,CategoryName="Test Category 1"},
            new Category{ID=2,CategoryName="Test Category 2"},
            new Category{ID=3,CategoryName="Test Category 3"},

        };

        public static List<Category> FakeCategories = new List<Category>
        {
            new Category{ID=1,CategoryName="Fake Test Category 1"},
            new Category{ID=2,CategoryName="Fake Test Category 2"},
            new Category{ID=3,CategoryName="Fake Test Category 3"},

        };
    }
}
