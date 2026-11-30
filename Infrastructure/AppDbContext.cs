using Learning.Infrastructure.Idempotency;
using Learning.Model;
using Microsoft.EntityFrameworkCore;

namespace Learning.Infrastructure
{
    public class AppDbContext: DbContext
    {
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>(b =>
            {
                b.Property(o => o.OrderId).ValueGeneratedNever();
                b.OwnsMany(o => o.Items);
            });

            modelBuilder.Entity<IdempotencyRecord>(b =>
            {
                b.HasIndex(x => x.Key).IsUnique();
                b.HasOne<Order>()
                 .WithMany()
                 .HasForeignKey(x => x.OrderId);
            });
        }
    }
}
