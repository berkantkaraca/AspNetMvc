namespace MVC_Identity.Models.Entities
{
    public class OrderDetail
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        //NP
        public Order Order { get; set; }
        public Product Product { get; set; }
    }
}
