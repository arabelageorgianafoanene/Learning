namespace Learning.Infrastructure.Exceptions
{
    public sealed class ConcurrencyConflictException(string message, Exception? exception) : Exception(message, exception);   
}
