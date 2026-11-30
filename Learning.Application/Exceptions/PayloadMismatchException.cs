namespace Learning.Application.Exceptions
{
    public sealed class PayloadMismatchException(string message) : Exception(message);
}
