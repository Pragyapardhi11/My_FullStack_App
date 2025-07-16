
using Microsoft.EntityFrameworkCore;
using SmartWings.Application.Contracts;
using SmartWings.Application.Services;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DataContext;
using SmartWings.Infrastructure.DataContext;
using SmartWings.Infrastructure.Repositories;

namespace SmartWings.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.


            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<FlightDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("FlightDbConnection"),
                b => b.MigrationsAssembly("SmartWings.Infrastructure")
                )
            );

            builder.Services.AddScoped<IFlightService, FlightService>();
            builder.Services.AddScoped<IFlightRepository, FlightRepository>();
            builder.Services.AddScoped<AdminDashboardInterface, AdminDashboardservice>();
            builder.Services.AddScoped<IAdminDashboardContract, AdminDashboardRepository>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
