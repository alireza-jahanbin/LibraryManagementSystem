using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Application.Services
{
    public interface IOrderService
    {
        Task<Order?> GetByIdAsync(Guid id);
        Task<IEnumerable<Order>> GetAllAsync();
        Task<int> AddAsync(Order order);
        Task<int> UpdateAsync(Order order);
        Task<int> DeleteAsync(Guid id);
    }
}
