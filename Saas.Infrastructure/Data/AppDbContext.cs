using Microsoft.EntityFrameworkCore;
using Saas.Domain.Entities;
using Saas.Infrastructure.MultiTenancy;

namespace Saas.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        private readonly TenantProvider? _tenantProvider;

        public bool IsSeeding { get; set; }

        public AppDbContext(
            DbContextOptions<AppDbContext> options,
            TenantProvider? tenantProvider = null)
            : base(options)
        {
            _tenantProvider = tenantProvider;
        }

        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
        public DbSet<Subscription> Subscriptions => Set<Subscription>();
        public DbSet<ProcessedEvent> ProcessedEvents { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ================= Global Query Filters =================
            if (!IsSeeding && _tenantProvider != null)
            {
                // Filtre automatique par tenant pour chaque entité
                modelBuilder.Entity<Customer>()
                    .HasQueryFilter(c => c.TenantId == _tenantProvider.GetTenantId());

                modelBuilder.Entity<User>()
                    .HasQueryFilter(u => u.TenantId == _tenantProvider.GetTenantId());

                modelBuilder.Entity<Invoice>()
                    .HasQueryFilter(i => i.TenantId == _tenantProvider.GetTenantId());
            }

            // ================= Configurations classiques =================
            modelBuilder.Entity<Invoice>()
                .Property(x => x.Total)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Invoice>()
                .HasOne(i => i.Customer)
                .WithMany()
                .HasForeignKey(i => i.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Customer → Tenant
            modelBuilder.Entity<Customer>()
                .HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(c => c.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation User → Tenant
            modelBuilder.Entity<User>()
                .HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(u => u.TenantId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation Invoice → Tenant (éviter cycle)
            modelBuilder.Entity<Invoice>()
                .HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(i => i.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }

        public override async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            ApplyTenant();

            return await base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyTenant()
        {
            if (_tenantProvider == null || IsSeeding) return;

            var tenantId = _tenantProvider.GetTenantId();

            foreach (var entry in ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added))
            {
                switch (entry.Entity)
                {
                    case Customer c: c.TenantId = tenantId; break;
                    case Invoice i: i.TenantId = tenantId; break;
                    case User u: u.TenantId = tenantId; break;
                }
            }
        }
    }
}