using Learning.Infrastructure.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Learning.Infrastructure
{
    public class UnitOfWork(AppDbContext context) : Application.IUnityOfWork
    {
        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            try
            {
                await context.SaveChangesAsync(cancellationToken);
            }
            catch(DbUpdateConcurrencyException con)
            {
                throw new ConcurrencyConflictException("Concurrency conflict occurred while saving changes.", con);
            }
            catch(DbUpdateException ex) when(ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                throw new DuplicateKeyException("Duplicate key error occurred while saving changes.", ex);
            }            
        }
    }
}
