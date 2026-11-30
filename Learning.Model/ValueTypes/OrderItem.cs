namespace Learning.Model.ValueTypes
{
    public record OrderItem
    {
        public Guid ProductId { get; init; }
        public int Quantity { get; init; }
        public OrderItem(Guid productId, int quatity)
        {
            if (productId == Guid.Empty)
            {
                throw new ArgumentException("The argument cannot be empty", nameof(productId));
            }

            if (quatity <= 0)
            {
                throw new ArgumentException("The argument cannot be lessor equal to zero!");
            }

            ProductId = productId;
            Quantity = quatity;
        }
    }
}
