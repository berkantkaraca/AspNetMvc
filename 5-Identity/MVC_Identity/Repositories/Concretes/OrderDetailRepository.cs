
using MVC_Identity.Models.Context;
using MVC_Identity.Models.Entities;
using MVC_Identity.Repositories.Abstracts;

namespace MVC_Identity.Repositories.Concretes
{
    public class OrderDetailRepository : Repository<OrderDetail>, IOrderDetailRepository
    {
        public OrderDetailRepository(ProjectContext context) : base(context)
        {
        }


      }
}
