using LibraryManagementSystem.Application.Interfaces;
using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Application.Services
{
    public class BookService : IBookService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Book?> GetByIdAsync(Guid id)
        {
            return await _unitOfWork.Books.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _unitOfWork.Books.GetAllAsync();
        }

        public async Task<int> AddAsync(Book book)
        {
            await _unitOfWork.Books.AddAsync(book);
            return await _unitOfWork.CompleteAsync();
        }

        public async Task<int> UpdateAsync(Book book)
        {
            await _unitOfWork.Books.UpdateAsync(book);
            return await _unitOfWork.CompleteAsync();
        }

        public async Task<int> DeleteAsync(Guid id)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(id);
            if (book == null)
            {
                // Or throw an exception, depending on desired behavior
                return 0;
            }
            await _unitOfWork.Books.DeleteAsync(book);
            return await _unitOfWork.CompleteAsync();
        }
    }
}
