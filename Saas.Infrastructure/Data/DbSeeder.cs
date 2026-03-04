using Saas.Domain.Entities;

namespace Saas.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        db.IsSeeding = true;

        if (!db.Tenants.Any())
        {
            var tenantA = new Tenant
            {
                Id = Guid.Parse(
                    "11111111-1111-1111-1111-111111111111"),
                Name = "Tenant A"
            };

            var tenantB = new Tenant
            {
                Id = Guid.Parse(
                    "22222222-2222-2222-2222-222222222222"),
                Name = "Tenant B"
            };

            db.Tenants.AddRange(tenantA, tenantB);

            await db.SaveChangesAsync();
        }

        db.IsSeeding = false;
    }
}