using Learning.Application;
using Learning.Application.DTO;
using Learning.Application.Idempotency;

namespace Learning.Infrastructure.Idempotency
{
    public class ServiceIdempotency 
    {
        private readonly IIdempotencyRepository _idempotencyRepository;     
        public ServiceIdempotency(IIdempotencyRepository idempotencyRepository)
        {
            _idempotencyRepository = idempotencyRepository;                             
        }

        public async Task CreateRecordAsync(IdempotencyRecord record, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            await _idempotencyRepository.AddAsync(record, cancellationToken);
        }

        public async Task<IdempotencyEntity> GetRecordAsync(Guid clientId, Guid key, CreateOrderDTO createOrderDto, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var record = await _idempotencyRepository.GetRecordAsync(clientId, key, cancellationToken);
                      
            if(record == null)
            {
                return new IdempotencyEntity
                {
                    Status = IdempotencyIdentity.NotFound
                };
            }

            var requestHash = RequestHandler.ComputeRequestHash(createOrderDto);

            if (!string.Equals(record.RequestHash, requestHash, StringComparison.OrdinalIgnoreCase))
            {
                return new IdempotencyEntity
                {
                    Status = IdempotencyIdentity.PayloadMismatch
                };
            }

            return new IdempotencyEntity
            {
                Status = IdempotencyIdentity.Found,
                OrderId = record.OrderId
            };
        }       
    }
}
