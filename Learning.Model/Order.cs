using Learning.Model.ValueTypes;
using System.Diagnostics.CodeAnalysis;

namespace Learning.Model
{
    public class Order
    {
        private List<OrderItem> _items = new List<OrderItem>();

        public required  Guid OrderId { get; init; }
        public required Guid CustomerId { get; init; }

        public IReadOnlyList<OrderItem> Items { 
            get => _items.AsReadOnly();
            private set=> _items = value.ToList(); }

        [SetsRequiredMembers]
        public Order(Guid customerId, IReadOnlyList<OrderItem> orderItems)
        {
            if(customerId == Guid.Empty)
            {
                throw new ArgumentException("This argument cannot be empty", nameof(CustomerId));
            }

            if(orderItems == null || orderItems.Count == 0)
            {
                throw new ArgumentException("It should be at least one item in the list", nameof(orderItems));
            }
                        
            OrderId = Guid.NewGuid();
            CustomerId = customerId;
            Items = orderItems;
        }        
    }
}
