using Learning.Application.Idempotency;
using Microsoft.EntityFrameworkCore;

namespace Learning.Infrastructure.Idempotency
{
    public class IdempotencyRepository : IIdempotencyRepository
    {
        private readonly AppDbContext _dbContext;

        public IdempotencyRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        
        public async Task AddAsync(IdempotencyRecord idempotencyRecord, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await _dbContext.IdempotencyRecords.AddAsync(idempotencyRecord, cancellationToken);
        }

        public async Task<IdempotencyRecord?> GetRecordAsync(Guid clientId, Guid key, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return await _dbContext.IdempotencyRecords.FirstOrDefaultAsync(r => r.ClientId == clientId && r.Key == key, cancellationToken);
        }
    }
}
