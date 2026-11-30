using Learning.Model.ValueTypes;

namespace Learning.Application.DTO
{
    public record CreateOrderDTO(Guid CustomerId, DateTime OrderDate, IReadOnlyList<OrderItem> OrderItems);    
}
