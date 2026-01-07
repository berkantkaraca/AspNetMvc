using MVC_Identity.Models.Context;
using MVC_Identity.Models.Entities;
using MVC_Identity.Repositories.Abstracts;

namespace MVC_Identity.Repositories.Concretes


{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ProjectContext context) : base(context)
        {

        }
    }
}
