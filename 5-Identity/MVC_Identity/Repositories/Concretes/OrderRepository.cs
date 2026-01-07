
using MVC_Identity.Models.Context;
using MVC_Identity.Models.Entities;
using MVC_Identity.Repositories.Abstracts;



namespace MVC_Identity.Repositories.Concretes
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(ProjectContext context) : base(context)
        { 
        }

    }
}
