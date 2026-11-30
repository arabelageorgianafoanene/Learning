using System.Net;

namespace Learning.Infrastructure.Idempotency
{
    public record IdempotencyRecord(Guid Id, Guid ClientId, Guid Key, string RequestHash, Guid OrderId, DateTime CreatedAt);
}
