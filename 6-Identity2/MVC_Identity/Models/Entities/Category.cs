namespace MVC_Identity.Models.Entities
{

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int? ParentCategoryId { get; set; }

        // NP

        public virtual Category? ParentCategory { get; set; }
        public virtual ICollection<Product> Products { get; set; }
    }
}
