using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Application.Services
{
    public interface IBookService
    {
        Task<Book?> GetByIdAsync(Guid id);
        Task<IEnumerable<Book>> GetAllAsync();
        Task<int> AddAsync(Book book);
        Task<int> UpdateAsync(Book book);
        Task<int> DeleteAsync(Guid id);
    }
}
