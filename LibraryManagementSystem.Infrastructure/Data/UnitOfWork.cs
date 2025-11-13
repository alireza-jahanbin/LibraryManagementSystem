using LibraryManagementSystem.Application.Interfaces;

namespace LibraryManagementSystem.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly LibraryDbContext _context;

        public IBookRepository Books { get; }
        public IOrderRepository Orders { get; }


        public UnitOfWork(
            LibraryDbContext context,
            IBookRepository bookRepository,
            IOrderRepository orderRepository)
        {
            _context = context;
            Books = bookRepository;
            Orders = orderRepository;
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }


    }
}
