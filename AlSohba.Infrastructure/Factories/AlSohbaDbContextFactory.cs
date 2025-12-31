using AlSohba.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace AlSohba.Infrastructure.Factories
{
    public class AlSohbaDbContextFactory : IDesignTimeDbContextFactory<AlSohbaDbContext>
    {
        public AlSohbaDbContext CreateDbContext(string[] args)
        {
            var basePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "AlSohba.API");

            var config = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<AlSohbaDbContext>();
            optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultConnection"));

            return new AlSohbaDbContext(optionsBuilder.Options);
        }
    }
}
