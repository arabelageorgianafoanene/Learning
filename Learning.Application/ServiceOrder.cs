using Learning.Application;
using Learning.Application.DTO;
using Learning.Application.Exceptions;
using Learning.Application.Idempotency;
using Learning.Application.Mappers;
using Learning.Infrastructure.Idempotency;

namespace Learning.Application
{
    public class ServiceOrder : IServiceOrder
    {
        private readonly IOrderRepository _repository;
        private readonly ServiceIdempotency _idempotencyService;
        private readonly IUnityOfWork _unityOfWork;

        public ServiceOrder(IOrderRepository repository, ServiceIdempotency idempotencyService, IUnityOfWork unityOfWork)
        {
            _repository = repository;
            _idempotencyService = idempotencyService;
            _unityOfWork = unityOfWork;
        }

        public async Task<CreateOrderResult> CreateOrder(Guid idempotencyKey, Guid clientID, CreateOrderDTO createOrderDTO, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var idempotencyEntity = await _idempotencyService.GetRecordAsync(clientID, idempotencyKey, createOrderDTO, cancellationToken);

            if (idempotencyEntity != null)
            {
                if (idempotencyEntity.Status == IdempotencyIdentity.PayloadMismatch)
                {
                    throw new PayloadMismatchException("Order payload does not match existing record.");
                }

                if (idempotencyEntity.Status == IdempotencyIdentity.Found)
                {
                    var orderFound = await _repository.GetOrderById(idempotencyEntity.OrderId, cancellationToken);

                    if (orderFound == null)
                    {
                        throw new DataInconsistencyException("Idempotency record found but associated order not found.");
                    }

                    return new CreateOrderResult(Mapper.MapToOrderDto(orderFound), false);
                }
            }

            var order = Mapper.MapToOrder(createOrderDTO);
            await _repository.AddOrder(order, cancellationToken);
            var record = new IdempotencyRecord(clientID, idempotencyKey, RequestHandler.ComputeRequestHash(createOrderDTO), order.OrderId, DateTime.UtcNow);
            await _idempotencyService.CreateRecordAsync(record, cancellationToken);
                        
            await _unityOfWork.SaveChangesAsync(cancellationToken);
            
            return new CreateOrderResult(Mapper.MapToOrderDto(order), WasCreated: true);
        }

        public async Task<OrderDTO?> GetOrderById(Guid orderId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var order =  await _repository.GetOrderById(orderId, cancellationToken);

            return order is null ? throw new NotFoundException($"Order with ID {orderId} not found.") : Mapper.MapToOrderDto(order);
        }
    }
}
