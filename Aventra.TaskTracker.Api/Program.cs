using Aventra.TaskTracker.Core.ProjectManagement;
using Aventra.TaskTracker.Core.ProjectTaskManagement;
using Aventra.TaskTracker.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Aventra.TaskTracker.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers();
            builder.Services.AddDbContext<TaskTrackerDb>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("TaskTracker")));
            builder.Services.AddScoped<IProjectManager, ProjectManager>();
            builder.Services.AddScoped<IProjectTaskManager, ProjectTaskManager>();

            WebApplication app = builder.Build();
            app.MapControllers();
            app.Run();
        }
    }
}
