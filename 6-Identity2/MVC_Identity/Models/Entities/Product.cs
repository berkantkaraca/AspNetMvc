namespace MVC_Identity.Models.Entities
{
    public class Product
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string SupplierName { get; set; }
        public string ImageUrl { get; set; }
        public decimal PriceWithVAT { get; set; }
        public int CategoryId { get; set; }

        //NP
        public virtual Category Category { get; set; }


    }
}
