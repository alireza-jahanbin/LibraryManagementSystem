namespace LibraryManagementSystem.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IBookRepository Books { get; }
        IOrderRepository Orders { get; }

        Task<int> CompleteAsync();
    }
}
