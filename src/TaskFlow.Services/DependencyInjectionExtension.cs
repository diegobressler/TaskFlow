using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Services.Tasks.Create;
using TaskFlow.Services.Tasks.Delete;
using TaskFlow.Services.Tasks.GetAll;
using TaskFlow.Services.Tasks.GetById;
using TaskFlow.Services.Tasks.Update;

namespace TaskFlow.Services
{
    public static class DependencyInjectionExtension
    {
        public static void AddServices(this IServiceCollection services)
        {
            services.AddScoped<ICreateTaskService, CreateTaskService>();
            services.AddScoped<IGetAllTasksService, GetAllTasksService>();
            services.AddScoped<IGetTaskByIdService, GetTaskByIdService>();
            services.AddScoped<IUpdateTaskService, UpdateTaskService>();
            services.AddScoped<IDeleteTaskService, DeleteTaskService>();
        }
    }
}
