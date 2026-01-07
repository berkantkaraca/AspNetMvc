
using MVC_DataTransfer.Context;
using MVC_DataTransfer.Models.Entities;
using MVC_DataTransfer.Repositories.Abstracts;

namespace MVC_DataTransfer.Repositories.Concretes
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(MyContext context) : base(context)
        {
        }

    }
}
