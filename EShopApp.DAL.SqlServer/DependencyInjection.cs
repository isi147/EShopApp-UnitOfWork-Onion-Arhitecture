using EShopApp.DAL.SqlServer.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EShopApp.DAL.SqlServer;

public static class DependencyInjection
{
     public static IServiceCollection AddSqlServerDALServices(this IServiceCollection services,string connectionString)
    {
        services.AddDbContext<EShopDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}
