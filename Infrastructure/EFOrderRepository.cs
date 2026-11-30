using Learning.Application;
using Learning.Model;


namespace Learning.Infrastructure
{
    public class EFOrderRepository : IOrderRepository   
    {
        private readonly AppDbContext _dbContext;

        public EFOrderRepository(AppDbContext context)
        {
            _dbContext = context;
        }
        public async Task AddOrder(Order order, CancellationToken cancellationToken)
        {
            await _dbContext.Orders.AddAsync(order, cancellationToken);            
        }

        public async Task<Order?> GetOrderById(Guid orderId, CancellationToken cancellationToken)
        {
            return await _dbContext.Orders.FindAsync(new object[] { orderId }, cancellationToken);
        }
    }
}
