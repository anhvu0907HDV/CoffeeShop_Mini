using CoffeeShop.Application.Interfaces.Services;
using CoffeeShop.Infrastructure.Identity;
using CoffeeShop.Infrastructure.Persistence;
using CoffeeShop.Infrastructure.Persistence.Interceptors;
using CoffeeShop.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace CoffeeShop.Infrastructure.Extensions
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<AuditInterceptor>();
            services.AddScoped<JwtService>();
            services.AddScoped<IRedisService, RedisService>();
            services.AddTransient<IEmailService, EmailService>();
            // Redis
            var redisConn = configuration["RedisSettings:ConnectionString"]
                ?? throw new Exception("Redis connection string missing!");

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConn;
                options.InstanceName = "CoffeeShop_";
            });
            // Email settings
            services.Configure<EmailSettings>(configuration.GetSection("MailSettings"));
            
            return services;
        }
    }
}
