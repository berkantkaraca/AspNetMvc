using Microsoft.EntityFrameworkCore;
using MVC_Identity.Models.DTOs;
using MVC_Identity.Models.Entities;
using MVC_Identity.Repositories.Abstracts;
using MVC_Identity.Repositories.Concretes;
using MVC_Identity.Services.Abstracts;

namespace MVC_Identity.Services.Concretes
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<Order> AddAsync(Order order)
        {
            return await _orderRepository.AddAsync(order);
        }

        public async Task DeleteAsync(int id)
        {
            var orders = await _orderRepository.GetAllAsync();
            var order = orders.FirstOrDefault(x => x.Id == id);

            if (order == null)
                throw new Exception("Order not found");

            await _orderRepository.DeleteAsync(order);
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _orderRepository.GetAllAsync();
        }


        public async Task<List<OrderListDto>> GetForListAsync()
        {
           return await _orderRepository.GetAll()
                .Include(o => o.AppUser)
                .Select(o => new OrderListDto
                {
                    Id = o.Id,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Username = o.AppUser.UserName
                }).ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _orderRepository.GetByIdAsync(id);

        }

        public async Task UpdateAsync(Order order)
        {
            await _orderRepository.UpdateAsync(order);
        }
    }
}
