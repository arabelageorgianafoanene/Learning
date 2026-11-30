using Learning.Application.DTO;
using Learning.Model;

namespace Learning.Application.Mappers
{
    public class Mapper
    {
        public static OrderDTO MapToOrderDto(Order order)
        {
            if(order == null)
            {
                throw new ArgumentNullException(nameof(order));
            }

            return new OrderDTO
            (
                order.OrderId,
                order.CustomerId,
                order.Items
            );
        }

        public static Order MapToOrder(CreateOrderDTO dto)
        {
            if(dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            return new Order
                (
                dto.CustomerId,
                dto.OrderItems
            );
        }
    }
}
