namespace Learning.Application.Idempotency
{
    public class IdempotencyEntity
    {
        public Guid OrderId { get; set; }
        public IdempotencyIdentity Status { get; set; }
    }

    public enum IdempotencyIdentity
    {
        Found,
        NotFound,
        PayloadMismatch
    }
}
