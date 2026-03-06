using Microsoft.Extensions.DependencyInjection;
using SmartTaskManager.src.SmartTaskManager.Application.Interfaces;
using SmartTaskManager.src.SmartTaskManager.Application.Services;
using SmartTaskManager.src.SmartTaskManager.Domain.Interfaces;
using SmartTaskManager.src.SmartTaskManager.Infrastructure.Persistence;

namespace SmartTaskManager.src.SmartTaskManager.CLI.DI
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ITaskService, TaskService>();
            return services;
        }

        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<ITaskRepository, JsonTaskRepository>();
            return services;
        }
    }
}
