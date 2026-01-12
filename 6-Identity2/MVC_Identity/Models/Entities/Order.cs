
namespace MVC_Identity.Models.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public int AppUserId { get; set; }


        // Navigation property
        public virtual AppUser AppUser { get; set; }
    


        public decimal TotalAmount { get; set; }

  
        public ICollection<OrderDetail> OrderDetails { get; set; }

    }
}

