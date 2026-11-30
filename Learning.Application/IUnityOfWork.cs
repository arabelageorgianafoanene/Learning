namespace Learning.Application
{
    public interface IUnityOfWork
    {
        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
