

namespace Learning.Infrastructure.Exceptions
{
    sealed class DuplicateKeyException(string message, Exception? exception) : Exception(message, exception);
}
