
using Event_Booking_Application.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Microsoft.Extensions.Options;
using FluentValidation;
using FluentValidation.AspNetCore;
using System.Reflection;
using Event_Booking_Application.Dto.RequestDto;
using Event_Booking_Application.Services;

namespace Event_Booking_Application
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
            builder.Services.AddValidatorsFromAssemblyContaining<Program>();
            builder.Services.AddFluentValidationAutoValidation();
            builder.Services.AddScoped<IVenueServices, VenueServices>();
            builder.Services.AddScoped<IEventService, EventService>();
            builder.Services.AddScoped<IEvent_BookingServices, Event_BookingServices>();
            //builder.Services.AddAuthorization(Options =>
            //{
            //    Options.AddPolicy("AdminOnly", policy => policy.RequireClaim("Admin"));
            //    Options.AddPolicy("UserOnly", policy => policy.RequireClaim("User"));
            //});

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            //builder.Servicers.addDbContext<ApplicationDbContext>(options =>
            //{
            //    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            //});

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
