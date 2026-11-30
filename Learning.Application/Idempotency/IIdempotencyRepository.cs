using Learning.Infrastructure.Idempotency;

namespace Learning.Application.Idempotency
{
    public interface IIdempotencyRepository
    {
        Task<IdempotencyRecord?> GetRecordAsync(Guid clientId, Guid key, CancellationToken cancellationToken);
        Task AddAsync(IdempotencyRecord idempotencyRecord, CancellationToken cancellationToken);
    }
}
