using LinqToDB;
using MiniShop.Generated;

namespace MiniShop.Extensions;

public static class DatabaseExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddDatabase(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MiniShop")
                                   ?? throw new InvalidOperationException("Connection string is missing");

            var options = new DataOptions().UsePostgreSQL(connectionString);

            services.AddScoped<MiniShopDb>(_ => new MiniShopDb(options));

            return services;
        }
    }
}