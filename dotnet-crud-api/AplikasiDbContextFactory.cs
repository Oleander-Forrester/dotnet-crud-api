using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace dotnet_crud_api.Data
{
    // Factory ini akan dipakai oleh dotnet ef saat design-time
    public class AplikasiDbContextFactory : IDesignTimeDbContextFactory<AplikasiDbContext>
    {
        public AplikasiDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AplikasiDbContext>();
            
            // GANTI 'YourConnectionString' DENGAN CONNECTION STRING KAMU YANG BENAR
            // Contoh Connection String untuk SQL Server Lokal:
            string connectionString =
                "Server=(localdb)\\mssqllocaldb;Database=KatalogProdukDb;Trusted_Connection=True;MultipleActiveResultSets=true";

            optionsBuilder.UseSqlServer(connectionString);

            return new AplikasiDbContext(optionsBuilder.Options);
        }
    }
}