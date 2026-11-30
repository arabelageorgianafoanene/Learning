using Learning.Application.DTO;

namespace Learning.Application
{
    public interface IServiceOrder
    {
        Task<CreateOrderResult> CreateOrder(Guid idempotencyKey, Guid clientID, CreateOrderDTO createOrderDTO, CancellationToken cancellationToken);    
        Task<OrderDTO?> GetOrderById(Guid orderId, CancellationToken cancellationToken);
    }
}
