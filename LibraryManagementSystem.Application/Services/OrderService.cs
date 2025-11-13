using LibraryManagementSystem.Application.Interfaces;
using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Order?> GetByIdAsync(Guid id)
        {
            // Note: We are calling the repository method for Orders
            return await _unitOfWork.Orders.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _unitOfWork.Orders.GetAllAsync();
        }

        public async Task<int> AddAsync(Order order)
        {
            await _unitOfWork.Orders.AddAsync(order);
            return await _unitOfWork.CompleteAsync();
        }

        public async Task<int> UpdateAsync(Order order)
        {
            await _unitOfWork.Orders.UpdateAsync(order);
            return await _unitOfWork.CompleteAsync();
        }

        public async Task<int> DeleteAsync(Guid id)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);
            if (order == null)
            {
                return 0;
            }
            await _unitOfWork.Orders.DeleteAsync(order);
            return await _unitOfWork.CompleteAsync();
        }
    }
}
