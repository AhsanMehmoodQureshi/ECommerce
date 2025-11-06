
using Application.Interfaces;
using Infrastructure.Helper;
using Infrastructure.Repository;
using Infrastucture.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<IAccount, AccountServices>();
            services.AddScoped<ICategory,CategoryServices>();
            services.AddScoped<IProduct,ProductServices>();
            services.AddScoped<IFileService, FileService>();
            //services.AddScoped<IHttpContextAccessor>();
            // services.AddScoped<PasswordHasherHelper>();
            return services;
        }
    }

}
