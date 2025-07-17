using Microsoft.EntityFrameworkCore;
using SmartWings.Application.Contracts;
using SmartWings.Application.Services;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DataContext;
using SmartWings.Infrastructure.Repositories;


namespace SmartWings.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Configure database context
            builder.Services.AddDbContext<FlightDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("FlightDbConnection"),
                    b => b.MigrationsAssembly("SmartWings.Infrastructure"))
            );

            // Flight module
            builder.Services.AddScoped<IFlightService, FlightService>();
            builder.Services.AddScoped<IFlightRepository, FlightRepository>();

            // Booking module
            builder.Services.AddScoped<IBookingRepository, BookingRepository>();
            builder.Services.AddScoped<IBookingService, BookingService>();

            // AdminDashBoard module
            builder.Services.AddScoped<AdminDashboardInterface, AdminDashboardservice>();
            builder.Services.AddScoped<IAdminDashboardContract, AdminDashboardRepository>();

            // Payment module
            builder.Services.AddScoped<IPaymentService, PaymentService>();
            builder.Services.AddScoped<IPaymentContract, PaymentRepository>();

            // Notification module
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddScoped<INotificationContract, NotificationRepository>();

            var app = builder.Build();

            // Configure middleware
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
