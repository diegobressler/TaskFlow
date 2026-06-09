using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Domain.Repositories;
using TaskFlow.Infrastructure.DataAccess.InMemory;

namespace TaskFlow.Infrastructure
{
    public static class DependencyInjectionExtension
    {
        public static void AddInfrastructure(this IServiceCollection services)
        {
            services.AddSingleton<ITaskRepository, TaskRepository>();
        }
    }
}
