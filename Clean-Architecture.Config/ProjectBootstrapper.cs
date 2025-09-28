using Clean_Architecture.Application.Products;
using Clean_Architecture.Contracts.SMSSender;
using Clean_Architecture.Domain.Orders.Repository;
using Clean_Architecture.Domain.Products.Repository;
using Clean_Architecture.Infrastructure;
using Clean_Architecture.Infrastructure.Persistent.Memory;
using Clean_Architecture.Infrastructure.Persistent.Memory.Orders;
using Clean_Architecture.Infrastructure.Persistent.Memory.Products;
using Microsoft.Extensions.DependencyInjection;

namespace Clean_Architecture.Config;

public class ProjectBootstrapper
{
    public static void Initialize(IServiceCollection serviceCollection)
    {
        serviceCollection.AddTransient<IOrderRepository, OrderRepository>();
        serviceCollection.AddTransient<IProductService, ProductService>();
        serviceCollection.AddTransient<IProductRepository, ProductRepository>();
        serviceCollection.AddTransient<IOrderRepository, OrderRepository>();
        serviceCollection.AddScoped<ISMSService, SMSService>();
        serviceCollection.AddSingleton<FileContext>();
    }
}