namespace WebApplication2.Models.Repositories
{
    public interface IOrderRepository
    {
        Order? GetById(int id);
        void Add(Order order);
        bool TryPlaceOrder(Order order, IDictionary<int, int> quantities, out string? error);
        IList<Order> GetByUserId(string userId);
        IList<Order> GetAll();
    }
}