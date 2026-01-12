using MVC_Identity.Models.DTOs;
using MVC_Identity.Models.Entities;

namespace MVC_Identity.Services.Abstracts
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);
        Task<Order> AddAsync(Order order);
        Task UpdateAsync(Order order);
        Task DeleteAsync(int id);
        Task<List<OrderListDto>> GetForListAsync();

    }
}
