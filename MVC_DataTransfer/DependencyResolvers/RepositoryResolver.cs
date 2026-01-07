using MVC_DataTransfer.Repositories.Abstracts;
using MVC_DataTransfer.Repositories.Concretes;

namespace MVC_DataTransfer.DependencyResolvers
{
    public static class RepositoryResolver
    {
        public static void AddRepositoryService(this IServiceCollection services)
        {
            services.AddScoped<IProductRepository, ProductRepository>();
        }
    }
}
