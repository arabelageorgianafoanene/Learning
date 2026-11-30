using Learning.Model.ValueTypes;

namespace Learning.Application.DTO
{
    public record OrderDTO(Guid OrderId, Guid CustomerId, IReadOnlyList<OrderItem> Items);
}
