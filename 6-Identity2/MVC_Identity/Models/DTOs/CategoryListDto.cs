namespace MVC_Identity.Models.DTOs
{
    public class CategoryListDto
    {
        public int Id { get; set; }
        public string? ParentCategory { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
