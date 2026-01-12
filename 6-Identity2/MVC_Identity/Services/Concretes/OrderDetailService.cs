using MVC_Identity.Models.Entities;
using MVC_Identity.Repositories.Abstracts;
using MVC_Identity.Services.Abstracts;

namespace MVC_Identity.Services.Concretes
{
    public class OrderDetailService : IOrderDetailService
    {
        private readonly IOrderDetailRepository _orderDetailRepository;

        public OrderDetailService(IOrderDetailRepository orderDetailRepository)
        {
            _orderDetailRepository = orderDetailRepository;
        }

        public async Task<IEnumerable<OrderDetail>> GetAllAsync()
        {
            return await _orderDetailRepository.GetAllAsync();
        }

        public async Task<OrderDetail?> GetByIdAsync(int id)
        {
            return await _orderDetailRepository.GetByIdAsync(id);
        }

        public async Task<OrderDetail> AddAsync(OrderDetail orderDetail)
        {
            return await _orderDetailRepository.AddAsync(orderDetail);
        }

        public async Task UpdateAsync(OrderDetail orderDetail)
        {
            await _orderDetailRepository.UpdateAsync(orderDetail);
        }

        public async Task DeleteAsync(int id)
        {
            var orderDetails = await _orderDetailRepository.GetAllAsync();
            var orderDetail = orderDetails.FirstOrDefault(x => x.Id == id);

            if (orderDetail == null)
                throw new Exception("OrderDetail not found");

            await _orderDetailRepository.DeleteAsync(orderDetail);
        }
    }
}
