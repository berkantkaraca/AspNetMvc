namespace MVC_Identity.Models.DTOs
{
    public class OrderListDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string Username { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
