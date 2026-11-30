using Learning.Model;

namespace Learning.Application
{
    public interface IOrderRepository
    {
        Task AddOrder(Order order, CancellationToken cancellationToken);
        Task<Order?> GetOrderById(Guid orderId, CancellationToken cancellationToken);
    }
}
