using System;
using Aventra.TaskTracker.Core.ProjectManagement;
using Aventra.TaskTracker.Core.ProjectTaskManagement;
using Aventra.TaskTracker.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;

namespace Aventra.TaskTracker.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            if (builder.Environment.IsDevelopment())
            {
                builder.Configuration.AddJsonFile("appsettings.Development.Local.json", optional: true)
                    .AddEnvironmentVariables()
                    .AddCommandLine(args);
            }

            string connectionString = builder.Configuration.GetConnectionString("TaskTrackerDb")
                ?? throw new InvalidOperationException("Connection string 'TaskTrackerDb' is missing.");

            builder.Services.AddControllers();
            builder.Services.AddSwaggerGen(options =>
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "Aventra Task Tracker API", Version = "v1" }));
            builder.Services.AddDbContext<TaskTrackerDb>(options => options.UseSqlServer(connectionString));
            builder.Services.AddScoped<IProjectManager, ProjectManager>();
            builder.Services.AddScoped<IProjectTaskManager, ProjectTaskManager>();

            WebApplication app = builder.Build();

            using (IServiceScope scope = app.Services.CreateScope())
            {
                TaskTrackerDb db = scope.ServiceProvider.GetRequiredService<TaskTrackerDb>();
                db.Database.Migrate();
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                    options.SwaggerEndpoint("./v1/swagger.json", "Aventra Task Tracker API v1"));
            }

            app.MapControllers();
            app.Run();
        }
    }
}
